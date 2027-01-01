class Solution {
    public long[] countKConstraintSubstrings(String s, int k, int[][] queries) {
        long[] answers = new long[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int zeros = 0, ones = 0;
            int end = left - 1;
            long total = 0;
            for (int start = left; start <= right; start++) {
                while (end + 1 <= right) {
                    int nz = zeros + (s.charAt(end + 1) == '0' ? 1 : 0);
                    int no = ones + (s.charAt(end + 1) == '1' ? 1 : 0);
                    if (Math.min(nz, no) > k) break;
                    zeros = nz;
                    ones = no;
                    end++;
                }
                int count = end - start + 1;
                total += count;
                if (s.charAt(start) == '0') zeros--;
                else ones--;
            }
            answers[q] = total;
        }
        return answers;
    }
}
