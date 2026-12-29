class Solution {
    public int uniqueFlavorsAfterSharing(int[] candies, int k) {
        int best = 0;
        for (int start = 0; start <= candies.length - k; start++) {
            // Candies start to stop - 1 are given away.
            int stop = start + k;
            Set<Integer> flavors = new HashSet<>();
            for (int i = 0; i < start; i++) flavors.add(candies[i]);
            for (int i = stop; i < candies.length; i++) flavors.add(candies[i]);
            int distinct = flavors.size();
            best = Math.max(best, distinct);
        }
        return best;
    }
}
