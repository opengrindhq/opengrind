class Solution {
    public int minimumDistance(String word) {
        final int FREE = 26;
        int[][] gap = new int[27][27];
        for (int a = 0; a < 26; a++)
            for (int b = 0; b < 26; b++)
                gap[a][b] = Math.abs(a / 6 - b / 6) + Math.abs(a % 6 - b % 6);
        int[][] best = new int[27][27];
        for (int i = word.length() - 1; i >= 1; i--) {
            int c = word.charAt(i) - 'A';
            int[][] next = new int[27][27];
            for (int last = 0; last < 27; last++)
                for (int other = 0; other < 27; other++)
                    next[last][other] = Math.min(gap[last][c] + best[c][other], gap[other][c] + best[c][last]);
            best = next;
        }
        return best[word.charAt(0) - 'A'][FREE];
    }
}
