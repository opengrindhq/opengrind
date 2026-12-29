class Solution {
    public int longestSpan(int[] a1, int[] a2) {
        int best = 0;
        for (int start = 0; start < a1.length; start++) {
            int sum1 = 0, sum2 = 0;
            for (int end = start; end < a1.length; end++) {
                sum1 += a1[end];
                sum2 += a2[end];
                if (sum1 == sum2) {
                    int length = end - start + 1;
                    best = Math.max(best, length);
                }
            }
        }
        return best;
    }
}
