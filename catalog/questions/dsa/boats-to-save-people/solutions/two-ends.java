class Solution {
    public int numRescueBoats(int[] people, int limit) {
        int[] weights = people.clone();
        Arrays.sort(weights);
        int light = 0, heavy = weights.length - 1, boats = 0;
        while (light <= heavy) {
            // The heaviest person always takes a boat; the lightest joins them only if the pair fits.
            if (weights[light] + weights[heavy] <= limit) light++;
            heavy--;
            boats++;
        }
        return boats;
    }
}
