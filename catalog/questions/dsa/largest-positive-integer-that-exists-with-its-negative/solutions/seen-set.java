class Solution {
    public int findMaxK(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) seen.add(x);
        int best = -1;
        for (int x : nums) {
            // Only positive values count as k, and each one needs its negative in the list.
            if (x > 0 && seen.contains(-x) && x > best) best = x;
        }
        return best;
    }
}
