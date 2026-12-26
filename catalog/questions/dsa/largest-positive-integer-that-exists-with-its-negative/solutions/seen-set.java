class Solution {
    public int findMaxK(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) seen.add(x);
        int best = -1;
        for (int x : nums) {
            int opposite = -x;
            // Only positive values count as k, and each one needs its opposite in the list.
            boolean found = x > 0 && seen.contains(opposite);
            if (found && x > best) best = x;
        }
        return best;
    }
}
