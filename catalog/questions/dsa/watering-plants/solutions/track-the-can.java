class Solution {
    public int wateringPlants(int[] plants, int capacity) {
        int water = capacity;
        int steps = plants.length;
        for (int i = 0; i < plants.length; i++) {
            if (water < plants[i]) {
                // i steps back to the river, and i more to be where we were.
                int extra = 2 * i;
                steps += extra;
                water = capacity;
            }
            water -= plants[i];
        }
        return steps;
    }
}
