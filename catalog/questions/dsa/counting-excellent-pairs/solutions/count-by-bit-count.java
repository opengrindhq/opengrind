class Solution {
    public long countExcellentPairs(int[] nums, int k) {
        java.util.HashSet<Integer> distinct = new java.util.HashSet<>();
        for (int value : nums) {
            distinct.add(value);
        }
        long[] counts = new long[31];
        for (int value : distinct) {
            int ones = Integer.bitCount(value);
            counts[ones]++;
        }
        // Only the groups that hold a value can make a pair.
        java.util.ArrayList<Integer> groups = new java.util.ArrayList<>();
        for (int ones = 0; ones < 31; ones++) {
            if (counts[ones] > 0) {
                groups.add(ones);
            }
        }
        long total = 0;
        for (int a : groups) {
            for (int b : groups) {
                // The OR and AND of two values together carry the same 1 bits as the two values themselves.
                int score = a + b;
                long pairs = counts[a] * counts[b];
                if (score >= k) {
                    total += pairs;
                }
            }
        }
        return total;
    }
}
