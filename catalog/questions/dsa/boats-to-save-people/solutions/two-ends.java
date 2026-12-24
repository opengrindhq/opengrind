class Solution {
    public int numRescueBoats(int[] people, int limit) {
        int[] weights = people.clone();
        Arrays.sort(weights);
        int light = 0, heavy = weights.length - 1, boats = 0;
        while (light <= heavy) {
            int lightest = weights[light];
            int heaviest = weights[heavy];
            int total = lightest + heaviest;
            // The heaviest person always takes a boat; the lightest joins them only if the pair fits.
            if (total <= limit) light++;
            heavy--;
            boats++;
        }
        return boats;
    }
}
