/**
 * @param {number[]} plants
 * @param {number} capacity
 * @return {number}
 */
function wateringPlants(plants, capacity) {
    let water = capacity;
    let steps = plants.length;
    for (let i = 0; i < plants.length; i++) {
        if (water < plants[i]) {
            // Walk back to the river and out to this plant again.
            steps += 2 * i;
            water = capacity;
        }
        water -= plants[i];
    }
    return steps;
}
