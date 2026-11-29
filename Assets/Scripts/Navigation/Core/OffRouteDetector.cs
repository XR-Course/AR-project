using System;
using System.Collections.Generic;
using UnityEngine;

namespace CampusNavigation.Navigation.Core
{
    /// <summary>
    /// Detects when the user deviates from the planned route.
    /// Calculates the shortest distance to the route segments
    /// on the floor plane (XZ), ignoring camera height.
    /// </summary>
    public class OffRouteDetector
    {
        /// <summary>Max distance (m) from the route before the user is off-route/// </summary>
        public float OffRouteTolerance { get; }

        public OffRouteDetector(float offRouteTolerance = 2f)
        {
            if (offRouteTolerance <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(offRouteTolerance),
                    "OffRouteTolerance must be greater than zero.");
            }

            OffRouteTolerance = offRouteTolerance;
        }
        
        /// <summary>
        /// True when the user is further from the route
        /// than the allowed tolerance
        /// /// </summary>
        public bool IsOffRoute(Vector3 userPosition, IReadOnlyList<Vector3> waypoints)
        {
            if (waypoints == null || waypoints.Count < 2)
            {
                return false;
            }
            float minimumDistance = float.PositiveInfinity;

            for (int i = 0; i < waypoints.Count - 1; i++)
            {
                float distance = DistanceToSegment(
                    userPosition,
                    waypoints[i],
                    waypoints[i + 1]);
                
                minimumDistance = Math.Min(minimumDistance, distance);
            }
            return minimumDistance > OffRouteTolerance;
        }

        /// <summary>
        /// Returns the distance (m) from a position
        /// to a route segment on the floor plane.
        /// </summary>
        public static float DistanceToSegment(Vector3 position, Vector3 start, Vector3 end)
        {
            position.y = 0f;
            start.y = 0f;
            end.y = 0f;
            
            Vector3 segment = end - start;
            float lengthSquared = segment.sqrMagnitude;
            
            //Handle segments with identical opr nearly identical points.
            if(lengthSquared < 0.0001f)
                return Vector3.Distance(position, end);
            
            float t = Vector3.Dot(position - start, segment) / lengthSquared;
            
            // Keep the closest point within the segment.
            t = Mathf.Clamp01(t);

            Vector3 closestPoint = start + t * segment;
            
            return Vector3.Distance(position, closestPoint);
        }
    }
}