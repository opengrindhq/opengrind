class Solution {
    public int wateringPlants(int[] plants, int capacity) {
        int water = capacity;
        int steps = plants.length;
        for (int i = 0; i < plants.length; i++) {
            if (water < plants[i]) {
                // Walk back to the river and out to this plant again.
                steps += 2 * i;
                water = capacity;
            }
            water -= plants[i];
        }
        return steps;
    }
}
