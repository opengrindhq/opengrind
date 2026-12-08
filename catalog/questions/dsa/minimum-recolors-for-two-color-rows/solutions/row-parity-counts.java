class Solution {
    public int minRecolors(char[][] grid) {
        int total = 0;
        for (char[] row : grid) {
            int[] even = new int[26];
            int[] odd = new int[26];
            int ne = 0, no = 0;
            for (int i = 0; i < row.length; i++) {
                int k = row[i] - 'A';
                if (i % 2 == 0) { even[k]++; ne++; }
                else { odd[k]++; no++; }
            }
            int best = Integer.MAX_VALUE;
            for (int a = 0; a < 26; a++)
                for (int b = 0; b < 26; b++)
                    if (a != b) best = Math.min(best, (ne - even[a]) + (no - odd[b]));
            total += best;
        }
        return total;
    }
}
