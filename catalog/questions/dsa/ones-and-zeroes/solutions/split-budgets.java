class Solution {
    public int findMaxForm(String[] strs, int m, int n) {
        // best[z][o]: the most strings that fit into z zeros and o ones.
        int[][] best = new int[m + 1][n + 1];
        for (String s : strs) {
            int zeros = 0;
            for (char c : s.toCharArray()) {
                if (c == '0') zeros++;
            }
            int ones = s.length() - zeros;
            // Walking down keeps each string to one use.
            for (int z = m; z >= zeros; z--) {
                for (int o = n; o >= ones; o--) {
                    best[z][o] = Math.max(best[z][o], best[z - zeros][o - ones] + 1);
                }
            }
        }
        return best[m][n];
    }
}
