import java.util.*;

class Solution {
    public String longestDupSubstring(String s) {
        int n = s.length();
        int[] rank = new int[n];
        for (int i = 0; i < n; i++) rank[i] = s.charAt(i);
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        int[] fresh = new int[n];
        for (int step = 1; ; step *= 2) {
            final int[] r = rank;
            final int st = step;
            Comparator<Integer> cmp = (a, b) -> {
                if (r[a] != r[b]) return Integer.compare(r[a], r[b]);
                int ra = a + st < n ? r[a + st] : -1;
                int rb = b + st < n ? r[b + st] : -1;
                return Integer.compare(ra, rb);
            };
            Arrays.sort(order, cmp);
            fresh[order[0]] = 0;
            for (int idx = 1; idx < n; idx++)
                fresh[order[idx]] = fresh[order[idx - 1]] + (cmp.compare(order[idx - 1], order[idx]) < 0 ? 1 : 0);
            rank = fresh.clone();
            if (rank[order[n - 1]] == n - 1) break;
        }

        int[] where = new int[n];
        for (int idx = 0; idx < n; idx++) where[order[idx]] = idx;
        int[] shared = new int[n];
        int h = 0;
        for (int i = 0; i < n; i++) {
            if (where[i] > 0) {
                int j = order[where[i] - 1];
                while (i + h < n && j + h < n && s.charAt(i + h) == s.charAt(j + h)) h++;
                shared[where[i]] = h;
                if (h > 0) h--;
            } else {
                h = 0;
            }
        }

        int best = 0, at = 0;
        for (int idx = 1; idx < n; idx++) {
            if (shared[idx] > best) {
                best = shared[idx];
                at = order[idx];
            }
        }
        return s.substring(at, at + best);
    }
}
