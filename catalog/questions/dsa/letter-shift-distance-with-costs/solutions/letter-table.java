class Solution {
    public long shiftDistance(String s, String t, int[] nextCost, int[] previousCost) {
        long[][] best = new long[26][26];
        for (int a = 0; a < 26; a++) {
            long[] forward = new long[26];
            long[] backward = new long[26];
            for (int step = 1; step < 26; step++) {
                forward[step] = forward[step - 1] + nextCost[(a + step - 1) % 26];
                backward[step] = backward[step - 1] + previousCost[(a - step + 1 + 26) % 26];
            }
            for (int b = 0; b < 26; b++) {
                int d = (b - a + 26) % 26;
                best[a][b] = Math.min(forward[d], backward[(26 - d) % 26]);
            }
        }
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            total += best[s.charAt(i) - 'a'][t.charAt(i) - 'a'];
        }
        return total;
    }
}
