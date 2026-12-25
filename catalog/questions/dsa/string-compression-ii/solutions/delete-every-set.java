class Solution {
    public int getLengthOfOptimalCompression(String s, int k) {
        int n = s.length();
        int best = encoded(s);
        for (int removed = 1; removed <= Math.min(k, n); removed++) {
            // drop holds the positions to delete, in increasing order.
            int[] drop = new int[removed];
            for (int p = 0; p < removed; p++) drop[p] = p;
            do {
                StringBuilder t = new StringBuilder();
                int next = 0;
                for (int idx = 0; idx < n; idx++) {
                    if (next < removed && drop[next] == idx) next++;
                    else t.append(s.charAt(idx));
                }
                int length = encoded(t.toString());
                best = Math.min(best, length);
            } while (advance(drop, n));
        }
        return best;
    }

    private static int encoded(String t) {
        int size = 0, i = 0;
        while (i < t.length()) {
            int j = i;
            while (j < t.length() && t.charAt(j) == t.charAt(i)) j++;
            size += j - i == 1 ? 1 : 1 + Integer.toString(j - i).length();
            i = j;
        }
        return size;
    }

    // Moves drop on to the next set of positions of the same size. False when there is none.
    private static boolean advance(int[] drop, int n) {
        int size = drop.length, p = size - 1;
        while (p >= 0 && drop[p] == n - size + p) p--;
        if (p < 0) return false;
        drop[p]++;
        for (int q = p + 1; q < size; q++) drop[q] = drop[q - 1] + 1;
        return true;
    }
}
