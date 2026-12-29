import java.util.Arrays;

class Solution {
    public int maxPartitionsAfterOperations(String s, int k) {
        int n = s.length();
        // nxt[i][c]: first index >= i holding letter c, or n when there is none
        int[][] nxt = new int[n + 1][26];
        Arrays.fill(nxt[n], n);
        for (int i = n - 1; i >= 0; i--) {
            nxt[i] = nxt[i + 1].clone();
            nxt[i][s.charAt(i) - 'a'] = i;
        }
        // fresh[start]: pieces in s from start on, when a piece starts there and nothing changes
        int[] fresh = new int[n + 1];
        for (int start = n - 1; start >= 0; start--) {
            int[] row = nxt[start].clone();
            Arrays.sort(row);
            int cut = k < 26 ? row[k] : n;
            fresh[start] = 1 + fresh[cut];
        }
        int best = fresh[0];
        // The open piece just before position p: its letters, how many there are, and the pieces done before it.
        int mask = 0, size = 0, done = 0;
        for (int p = 0; p < n; p++) {
            int[] ahead = nxt[p + 1];
            int[] absent = new int[27 - size];
            int count = 0;
            for (int c = 0; c < 26; c++) {
                if ((mask >> c & 1) == 0) absent[count++] = ahead[c];
            }
            absent[count] = n;
            Arrays.sort(absent);
            int late = absent[k - size]; // the cut when the changed letter takes no extra place
            int early, later, before;
            if (size < k) {
                // A new letter takes one place, so the cut comes one new letter sooner.
                early = absent[k - size - 1];
                later = late;
                before = done;
            } else {
                // No place is left: a letter the open piece lacks starts the next piece at p.
                int[] nearest = Arrays.copyOf(ahead, 27);
                nearest[26] = n;
                Arrays.sort(nearest);
                early = nearest[k - 1];
                later = nearest[k];
                before = done + 1;
            }
            int joins = done + 1 + fresh[late];
            int splits = before + 1 + fresh[early];
            int slower = before + 1 + fresh[later];
            for (int x = 0; x < 26; x++) {
                // x is held already, or is new up to the cut, or comes again before it.
                int total = (mask >> x & 1) == 1 ? joins : early < ahead[x] ? splits : slower;
                best = Math.max(best, total);
            }
            int c = s.charAt(p) - 'a';
            if ((mask >> c & 1) == 1) continue;
            if (size == k) {
                done++;
                mask = 0;
                size = 0;
            }
            mask |= 1 << c;
            size++;
        }
        return best;
    }
}
