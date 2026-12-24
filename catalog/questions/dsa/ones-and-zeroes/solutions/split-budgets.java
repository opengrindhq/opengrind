class Solution {
    public int findMaxForm(String[] strs, int m, int n) {
        // best[z][o]: the most strings that fit in z zeros and o ones, using the strings seen so far.
        int[][] best = new int[m + 1][n + 1];
        for (String s : strs) {
            int zeros = 0;
            for (int k = 0; k < s.length(); k++) {
                if (s.charAt(k) == '0') zeros++;
            }
            int ones = s.length() - zeros;
            // Going down on both limits keeps each string to one use: the boxes it reads are not updated yet.
            for (int z = m; z >= zeros; z--) {
                int leftZeros = z - zeros;
                for (int o = n; o >= ones; o--) {
                    int leftOnes = o - ones;
                    int leave = best[z][o];
                    int rest = best[leftZeros][leftOnes];
                    int take = rest + 1;
                    if (take > leave) best[z][o] = take;
                }
            }
        }
        return best[m][n];
    }
}
