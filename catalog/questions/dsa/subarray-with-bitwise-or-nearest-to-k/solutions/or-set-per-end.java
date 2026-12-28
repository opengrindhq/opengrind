class Solution {
    public int minimumDifference(int[] nums, int k) {
        int best = Integer.MAX_VALUE;
        // Distinct ORs of the parts ending at the current number, shortest part first.
        List<Integer> ors = new ArrayList<>();
        for (int x : nums) {
            List<Integer> longer = new ArrayList<>();
            longer.add(x);  // x alone, then every earlier part with x added
            for (int v : ors) longer.add(v | x);
            ors = new ArrayList<>();
            for (int w : longer) {
                // A longer part only gains bits, so equal values sit side by side.
                if (ors.isEmpty() || w != ors.get(ors.size() - 1)) ors.add(w);
            }
            for (int w : ors) {
                int gap = Math.abs(k - w);
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
