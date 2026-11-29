using System;
using CampusNavigation.Navigation.Core;
using NUnit.Framework;
using UnityEngine;

namespace CampusNavigation.Navigation.Tests
{
    public class OffRouteDetectorTests
    {
        private OffRouteDetector detector;
        private Vector3[] waypoints;

        [SetUp]
        public void Setup()
        {
            detector = new OffRouteDetector(2f);
            
            // Straight route from (0,0,0) to (10,0,0).
            waypoints = new[]
            {
                new Vector3(0, 0, 0),
                new Vector3(10, 0, 0)
            };
        }

        [Test]
        public void NewDetector_DefaultTolerance_IsTwoMeters()
        {
            var defaultDetector = new OffRouteDetector();
            
            Assert.AreEqual(2f, defaultDetector.OffRouteTolerance);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void NewDetector_InvalidTolerance_Throws(float tolerance)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new OffRouteDetector(tolerance));
        }

        [Test]
        public void IsOffRoute_UseronRoute_ReturnsFalse()
        {
            Vector3 position = new Vector3(5, 0, 0);
            
            Assert.IsFalse(detector.IsOffRoute(position,waypoints));
        }
        [Test]
        public void IsOffRoute_UserOutsideTolerance_ReturnsFalse()
        {
            Vector3 position = new Vector3(5, 0, 3);
            
            Assert.IsTrue(detector.IsOffRoute(position,waypoints));
        }
        
        [Test]
        public void IsOffRoute_UserAtTolerance_ReturnsTrue()
        {
            // A position exactly 2m from the route is still on route
            Vector3 position = new Vector3(5, 0, 2);
            
            Assert.IsFalse(detector.IsOffRoute(position,waypoints));
        }

        [Test]
        public void DistanceToSegment_ignoreHeight()
        {
            // Camera height must not affect the floor distance
            Vector3 position = new Vector3(5, 1.7f, 0);

            float distance = OffRouteDetector.DistanceToSegment(
                position, waypoints[0], waypoints[1]);
            
            Assert.AreEqual(0f, distance, 0.001f);
        }

        [Test]
        public void DistanceToSegment_IdenticalPoints_ReturnsDistanceToPoint()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = Vector3.zero;
            Vector3 position = new Vector3(3, 0, 0);
            
            float distance = OffRouteDetector.DistanceToSegment(position, start, end);
            
            Assert.AreEqual(3f, distance, 0.001f);
        }

        [Test]
        public void DistanceToSegment_BeyondEndpoint_ReturnsDistanceToEndPoint()
        {
            // The closest point must remain wwithin the route segment.

            Vector3 position = new Vector3(13, 0, 0);
            
            float distance = OffRouteDetector.DistanceToSegment(position, waypoints[0], waypoints[1]);
            
            Assert.AreEqual(3f, distance, 0.001f);
        }

        [Test]
        public void IsOffRoute_MultipleSegments_UsesNearestSegment()
        {
            // L-shaped route with a turn at (10,0,0)
            var route = new[]
            {
                new Vector3(0, 0, 0),
                new Vector3(10, 0, 0),
                new Vector3(10, 10, 8)
            };
            
            //User is on the second segment of the route.
            Vector3 position = new Vector3(10, 0, 5);
            
            Assert.IsFalse(detector.IsOffRoute(position, route));
        }
        
        [Test]
        public void IsOffRoute_EmptyRoute_ReturnsFalse()
        {
          Assert.IsFalse(detector.IsOffRoute(Vector3.zero, Array.Empty<Vector3>()));
        }
    }
}