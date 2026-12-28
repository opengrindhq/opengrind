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
            // i steps back to the river, and i more to be where we were.
            const extra = 2 * i;
            steps += extra;
            water = capacity;
        }
        water -= plants[i];
    }
    return steps;
}
