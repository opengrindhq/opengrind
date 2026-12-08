class Solution {
    private static final int NONE = Integer.MAX_VALUE;

    public int shortestMatchingSubstring(String s, String p) {
        int firstStar = p.indexOf('*');
        int secondStar = p.indexOf('*', firstStar + 1);
        String first = p.substring(0, firstStar);
        String middle = p.substring(firstStar + 1, secondStar);
        String last = p.substring(secondStar + 1);
        int n = s.length();

        boolean[] starts = occurrences(s, first);
        int[] nextMiddle = nextTable(occurrences(s, middle), n);
        int[] nextLast = nextTable(occurrences(s, last), n);

        int best = NONE;
        for (int i = 0; i <= n; i++) {
            if (!starts[i]) continue;
            int j = nextMiddle[i + first.length()];
            if (j == NONE) continue;
            int k = nextLast[j + middle.length()];
            if (k == NONE) continue;
            best = Math.min(best, k + last.length() - i);
        }
        return best == NONE ? -1 : best;
    }

    // hits[q] is true when the pattern starts at position q of the text.
    private static boolean[] occurrences(String text, String pattern) {
        int n = text.length(), m = pattern.length();
        boolean[] hits = new boolean[n + 2];
        if (m == 0) {
            for (int q = 0; q <= n; q++) hits[q] = true;
            return hits;
        }
        int[] fail = new int[m];
        int k = 0;
        for (int q = 1; q < m; q++) {
            while (k > 0 && pattern.charAt(q) != pattern.charAt(k)) k = fail[k - 1];
            if (pattern.charAt(q) == pattern.charAt(k)) k++;
            fail[q] = k;
        }
        k = 0;
        for (int q = 0; q < n; q++) {
            while (k > 0 && text.charAt(q) != pattern.charAt(k)) k = fail[k - 1];
            if (text.charAt(q) == pattern.charAt(k)) k++;
            if (k == m) {
                hits[q - m + 1] = true;
                k = fail[k - 1];
            }
        }
        return hits;
    }

    // nxt[q] is the first start at or after q, or NONE when there is none.
    private static int[] nextTable(boolean[] hits, int n) {
        int[] nxt = new int[n + 2];
        nxt[n + 1] = NONE;
        for (int q = n; q >= 0; q--) nxt[q] = hits[q] ? q : nxt[q + 1];
        return nxt;
    }
}
