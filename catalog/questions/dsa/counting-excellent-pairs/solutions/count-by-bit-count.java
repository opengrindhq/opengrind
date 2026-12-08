class Solution {
    public long countExcellentPairs(int[] nums, int k) {
        java.util.HashSet<Integer> distinct = new java.util.HashSet<>();
        for (int value : nums) {
            distinct.add(value);
        }
        long[] counts = new long[31];
        for (int value : distinct) {
            counts[Integer.bitCount(value)]++;
        }
        long total = 0;
        for (int a = 0; a < 31; a++) {
            for (int b = 0; b < 31; b++) {
                // The OR and AND of two values together carry the same 1 bits as the two values themselves.
                if (a + b >= k) {
                    total += counts[a] * counts[b];
                }
            }
        }
        return total;
    }
}
