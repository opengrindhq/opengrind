class Solution {
    public int minSpecialSum(int[] arr) {
        int total = 0;
        for (int x : arr) total += x;
        int prefix = 0;
        int best = Integer.MAX_VALUE;
        for (int x : arr) {
            prefix += x;
            best = Math.min(best, prefix + (total - (prefix - x)));
        }
        return best;
    }
}
