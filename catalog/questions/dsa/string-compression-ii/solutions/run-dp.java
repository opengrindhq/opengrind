class Solution {
    public int getLengthOfOptimalCompression(String s, int k) {
        int n = s.length();
        int INF = 1000000;
        // best[i][left]: shortest encoding of s[i:] when at most `left` more letters may be deleted.
        int[][] best = new int[n + 1][k + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int left = 0; left <= k; left++) {
                int drop = left > 0 ? best[i + 1][left - 1] : INF;
                int keep = INF;
                if (n - i <= left) {
                    best[i][left] = 0;
                    continue;
                }
                int same = 0, diff = 0;
                for (int j = i; j < n; j++) {
                    if (s.charAt(j) == s.charAt(i)) {
                        same++;
                    } else {
                        diff++;
                        if (diff > left) break;
                    }
                    int runCost = encodedLength(same);
                    int rest = best[j + 1][left - diff];
                    keep = Math.min(keep, runCost + rest);
                }
                best[i][left] = Math.min(drop, keep);
            }
        }
        return best[0][k];
    }

    // A single letter is written alone; a longer run adds its count in decimal.
    private static int encodedLength(int count) {
        return count == 1 ? 1 : 1 + Integer.toString(count).length();
    }
}
