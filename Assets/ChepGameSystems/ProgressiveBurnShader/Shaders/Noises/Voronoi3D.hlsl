// --- Helper Functions ---

/**
 * @brief Generates a pseudo-random number between 0 and 1 from a single float input.
 * @param value The input float.
 * @return A pseudo-random float between 0 and 1.
 */
float Hash11(float value) 
{ 
    return frac(sin(value * 78.233) * 37534.54531); 
}

/**
 * @brief Generates a pseudo-random number between 0 and 1 from a float3 input.
 * @param gridCell The input vector, typically a grid cell coordinate.
 * @return A pseudo-random float between 0 and 1.
 */
float Hash31(float3 gridCell) 
{
    float hash = dot(gridCell, float3(107.3, 301.9, 84.2));
    return frac(sin(hash) * 37534.54531);
}

/**
 * @brief Generates a pseudo-random float3 vector from a single float input.
 * @param value The input float, typically a cell hash.
 * @return A pseudo-random float3 vector with components between 0 and 1.
 * @note Used to get a random offset for a point within its grid cell.
 */
float3 Hash13(float value)
{
    return float3(
        Hash11(value),
        Hash11(value + 213.5),
        Hash11(value - 141.3)
    );
}

/**
 * @brief Calculates the squared distance between two points.
 * @return The squared distance.
 * @note This is computationally cheaper than a true distance (which involves sqrt),
 * and for distance comparisons, the squared values are sufficient.
 */
float GetSquaredDistance(float3 pointA, float3 pointB) 
{ 
    float3 offset = pointA - pointB;
    return dot(offset, offset); // dot(v, v) is equivalent to v.x*v.x + v.y*v.y + ...
}

// --- Main Function ---

/**
 * @brief Calculates 3D Voronoi noise.
 * @param position The input sample position in 3D space.
 * @param density Controls the size and density of the Voronoi cells.
 * @param Out Returns the squared distance to the nearest feature point, forming the cell edges.
 * @param Cells Returns the unique ID (hash) of the grid cell that the current position belongs to.
 */
void Voronoi3D_float(float3 position, float density, out float Out, out float Cells) 
{
    // Apply density to scale the input space.
    // This allows for external control over the cell size.
    float3 scaledPosition = position * density;

    // Determine the base integer grid cell we are currently in.
    float3 gridCellBase = floor(scaledPosition);

    const int NEIGHBOUR_COUNT = 27; // A 3x3x3 cube of neighboring cells, including our own.
    float4 featurePoints[NEIGHBOUR_COUNT]; // An array to store data for the Voronoi feature points.

    // --- Step 1: Generate feature points in the neighboring grid cells ---
    int index = 0;
    for (int z = -1; z <= 1; ++z) 
    {
        for (int y = -1; y <= 1; ++y) 
        {
            for (int x = -1; x <= 1; ++x) 
            {
                // Get the coordinate of the neighboring cell
                float3 neighbourCell = gridCellBase + float3(x, y, z);
                
                // Generate a "random" ID for this cell
                float cellHash = Hash31(neighbourCell);
                
                // Generate a "random" offset for the point within this cell
                float3 pointOffset = Hash13(cellHash);
                
                // The final position of the feature point = grid cell coordinate + random offset
                float3 pointPosition = neighbourCell + pointOffset;
                
                // Store the feature point's position (xyz) and its unique ID (w)
                featurePoints[index] = float4(pointPosition, cellHash);
                index++;
            }
        }
    }

    // --- Step 2: Find the closest feature point ---
    float minDistance = 10000.0f; // Start with a large "infinite" distance
    float winningCellHash = 0.0f;

    for (int i = 0; i < NEIGHBOUR_COUNT; ++i) 
    {
        float dist = GetSquaredDistance(scaledPosition, featurePoints[i].xyz);
        if (dist < minDistance) 
        {
            minDistance = dist; // Found a closer point, update the minimum distance
            winningCellHash = featurePoints[i].w; // Store the ID of its cell
        }
    }

    // Return the results
    Out = minDistance;
    Cells = winningCellHash;
}