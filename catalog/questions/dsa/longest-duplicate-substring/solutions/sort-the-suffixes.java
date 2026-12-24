import java.util.*;

class Solution {
    public String longestDupSubstring(String s) {
        int n = s.length();
        // Sort the starting positions by the suffix that begins there. Each round ranks twice as many letters.
        int[] rank = new int[n];
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            rank[i] = s.charAt(i);
            order[i] = i;
        }
        for (int step = 1; ; step *= 2) {
            final int[] front = rank;
            final int[] back = new int[n];
            for (int i = 0; i < n; i++) back[i] = i + step < n ? rank[i + step] : -1;
            Comparator<Integer> compare = (a, b) ->
                front[a] != front[b] ? Integer.compare(front[a], front[b]) : Integer.compare(back[a], back[b]);
            Arrays.sort(order, compare);
            int[] fresh = new int[n];
            for (int idx = 1; idx < n; idx++) {
                int a = order[idx - 1], b = order[idx];
                fresh[b] = fresh[a] + (compare.compare(a, b) < 0 ? 1 : 0);
            }
            rank = fresh;
            if (rank[order[n - 1]] == n - 1) break;
        }

        // Measure how many letters each suffix shares with the one just above it (Kasai's method).
        int[] where = new int[n];
        for (int idx = 0; idx < n; idx++) where[order[idx]] = idx;
        int[] shared = new int[n];
        int h = 0;
        for (int i = 0; i < n; i++) {
            int place = where[i];
            if (place > 0) {
                int j = order[place - 1];
                while (i + h < n && j + h < n && s.charAt(i + h) == s.charAt(j + h)) h++;
                shared[place] = h;
                if (h > 0) h--;
            } else {
                h = 0;
            }
        }

        int best = 0, at = 0;
        for (int idx = 1; idx < n; idx++) {
            int length = shared[idx];
            if (length > best) {
                best = length;
                at = order[idx];
            }
        }
        return s.substring(at, at + best);
    }
}
