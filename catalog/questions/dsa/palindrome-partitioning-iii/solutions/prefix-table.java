class Solution {
    public int palindromePartition(String s, int k) {
        int n = s.length();
        // changes[i][j]: letters to change in s[i..j] to make it a palindrome.
        int[][] changes = new int[n][n];
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                int inner = length > 2 ? changes[i + 1][j - 1] : 0;
                int ends = s.charAt(i) != s.charAt(j) ? 1 : 0;
                changes[i][j] = inner + ends;
            }
        }
        final int INF = 1000000;
        // best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        for (int end = 1; end <= n; end++) best[end] = changes[0][end - 1];
        for (int pieces = 2; pieces <= k; pieces++) {
            int[] row = new int[n + 1];
            Arrays.fill(row, INF);
            for (int end = pieces; end <= n; end++) {
                for (int start = pieces - 1; start < end; start++) {
                    // The last piece is s[start..end-1]. The letters before it form one piece fewer.
                    int before = best[start];
                    int price = changes[start][end - 1];
                    int total = before + price;
                    row[end] = Math.min(row[end], total);
                }
            }
            best = row;
        }
        return best[n];
    }
}
