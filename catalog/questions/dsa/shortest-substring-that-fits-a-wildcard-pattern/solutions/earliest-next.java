class Solution {
    private static final int NONE = Integer.MAX_VALUE;

    public int shortestMatchingSubstring(String s, String p) {
        int firstStar = p.indexOf('*');
        int secondStar = p.indexOf('*', firstStar + 1);
        String first = p.substring(0, firstStar);
        String middle = p.substring(firstStar + 1, secondStar);
        String last = p.substring(secondStar + 1);
        int n = s.length();
        boolean[] firsts = occurrences(s, first);
        boolean[] middles = occurrences(s, middle);
        boolean[] lasts = occurrences(s, last);

        // nextMiddle[q] is the earliest copy of middle that begins at q or later.
        // nextLast is the same for last.
        int[] nextMiddle = new int[n + 2];
        int[] nextLast = new int[n + 2];
        nextMiddle[n + 1] = NONE;
        nextLast[n + 1] = NONE;
        for (int q = n; q >= 0; q--) {
            nextMiddle[q] = middles[q] ? q : nextMiddle[q + 1];
            nextLast[q] = lasts[q] ? q : nextLast[q + 1];
        }

        int best = NONE;
        for (int i = 0; i <= n; i++) {
            if (!firsts[i]) continue;
            int afterFirst = i + first.length();
            int j = nextMiddle[afterFirst];
            if (j == NONE) continue;
            int afterMiddle = j + middle.length();
            int k = nextLast[afterMiddle];
            if (k == NONE) continue;
            int length = k + last.length() - i;
            best = Math.min(best, length);
        }
        return best == NONE ? -1 : best;
    }

    // hits[q] is true when a copy of piece begins at place q of text.
    private static boolean[] occurrences(String text, String piece) {
        int n = text.length(), m = piece.length();
        boolean[] hits = new boolean[n + 2];
        if (m == 0) {
            // An empty piece fits at every place, the end of the text included.
            for (int q = 0; q <= n; q++) hits[q] = true;
            return hits;
        }

        // fail[t]: how many of the last letters of piece[0..t] also begin the piece, but not all t + 1.
        int[] fail = new int[m];
        int front = 0;
        for (int t = 1; t < m; t++) {
            while (front > 0 && piece.charAt(t) != piece.charAt(front)) front = fail[front - 1];
            if (piece.charAt(t) == piece.charAt(front)) front++;
            fail[t] = front;
        }

        int kept = 0;
        for (int place = 0; place < n; place++) {
            int before = kept;
            int matched = before;
            while (matched > 0 && text.charAt(place) != piece.charAt(matched)) matched = fail[matched - 1];
            if (text.charAt(place) == piece.charAt(matched)) matched++;
            // The next copy may begin inside a full one, so keep the letters that can belong to both.
            kept = matched == m ? fail[m - 1] : matched;
            int start = place - matched + 1;
            if (matched == m) hits[start] = true;
        }
        return hits;
    }
}
