import java.util.ArrayDeque;

class Solution {
    // A walk to go on with: where its next piece starts, and the pieces taken.
    private static class Walk {
        final int i;
        final String path;

        Walk(int i, String path) {
            this.i = i;
            this.path = path;
        }
    }

    // The digits a character can stand for: from low to high.
    private static int low(char c) {
        return c == '*' ? 1 : c - '0';
    }

    private static int high(char c) {
        return c == '*' ? 9 : c - '0';
    }

    public int numDecodings(String s) {
        final long MOD = 1000000007L;
        int n = s.length();
        long total = 0;
        ArrayDeque<Walk> pending = new ArrayDeque<>();
        pending.push(new Walk(0, ""));
        while (!pending.isEmpty()) {
            Walk walk = pending.pop();
            int i = walk.i;
            String path = walk.path;
            if (i == n) {
                total++; // every character is used: path is one decoding
                continue;
            }
            char c = s.charAt(i);
            for (int a = low(c); a <= high(c); a++) {
                if (a != 0) pending.push(new Walk(i + 1, path + " " + a)); // the piece is one character
            }
            if (i + 1 < n) {
                char d = s.charAt(i + 1);
                for (int a = low(c); a <= high(c); a++) {
                    for (int b = low(d); b <= high(d); b++) {
                        int code = a * 10 + b;
                        if (10 <= code && code <= 26) pending.push(new Walk(i + 2, path + " " + code)); // a pair
                    }
                }
            }
        }
        return (int) (total % MOD);
    }
}
