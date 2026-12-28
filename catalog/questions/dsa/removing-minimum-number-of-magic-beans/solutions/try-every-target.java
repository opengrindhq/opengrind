class Solution {
    public long minimumRemoval(int[] beans) {
        long best = 0;
        Set<Integer> targets = new HashSet<>();
        for (int b : beans) {
            best += b;
            targets.add(b);
        }
        for (int target : targets) {
            // Bags below the target are emptied; bags above it are trimmed down to it.
            long emptied = 0, trimmed = 0;
            for (int b : beans) {
                if (b < target) emptied += b;
                else trimmed += b - target;
            }
            long cost = emptied + trimmed;
            best = Math.min(best, cost);
        }
        return best;
    }
}
