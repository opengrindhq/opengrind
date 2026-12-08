class Solution {
    private static boolean targets(int[][] after, int f, int start, int[] need) {
        for (int e = 0; e < 10; e++) {
            int avail = after[e][start];
            if (e == f) {
                if (avail == 0) return false;
                need[e] = avail % 2 == 1 ? avail : avail - 1;
            } else {
                need[e] = avail - avail % 2;
            }
        }
        return true;
    }

    private static int lowerBound(int[] a, int x) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] < x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    public String largestEvenSubsequence(String digits) {
        int n = digits.length();
        int[] count = new int[10];
        for (int i = 0; i < n; i++) count[digits.charAt(i) - '0']++;
        int[][] pos = new int[10][];
        for (int d = 0; d < 10; d++) pos[d] = new int[count[d]];
        int[] filled = new int[10];
        for (int i = 0; i < n; i++) {
            int d = digits.charAt(i) - '0';
            pos[d][filled[d]++] = i;
        }
        int[][] after = new int[10][n + 1];
        for (int i = n - 1; i >= 0; i--) {
            for (int e = 0; e < 10; e++) after[e][i] = after[e][i + 1];
            after[digits.charAt(i) - '0'][i]++;
        }
        int[] need = new int[10];
        int bestDigit = -1, bestLen = 0;
        for (int f = 9; f >= 1; f--) {
            if (count[f] == 0) continue;
            if (!targets(after, f, pos[f][0] + 1, need)) continue;
            int len = 1;
            for (int x : need) len += x;
            if (len > bestLen) {
                bestDigit = f;
                bestLen = len;
            }
        }
        if (bestDigit < 0) return "0";
        int p = pos[bestDigit][0] + 1;
        targets(after, bestDigit, p, need);
        StringBuilder out = new StringBuilder();
        out.append((char) ('0' + bestDigit));
        int remaining = bestLen - 1;
        while (remaining > 0) {
            for (int d = 9; d >= 0; d--) {
                if (need[d] == 0) continue;
                int j = lowerBound(pos[d], p);
                if (j == pos[d].length) continue;
                int q = pos[d][j];
                need[d]--;
                boolean ok = true;
                for (int e = 0; e < 10 && ok; e++)
                    if (need[e] > after[e][q + 1]) ok = false;
                if (ok) {
                    out.append((char) ('0' + d));
                    p = q + 1;
                    remaining--;
                    break;
                }
                need[d]++;
            }
        }
        return out.toString();
    }
}
