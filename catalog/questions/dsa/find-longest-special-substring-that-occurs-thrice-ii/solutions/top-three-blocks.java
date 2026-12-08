class Solution {
    public int maximumLength(String s) {
        // For each letter, the three longest blocks seen so far, longest first.
        int[][] top = new int[26][3];
        int n = s.length();
        for (int i = 0; i < n; ) {
            int j = i;
            while (j < n && s.charAt(j) == s.charAt(i)) j++;
            int len = j - i;
            int[] t = top[s.charAt(i) - 'a'];
            for (int p = 0; p < 3; p++) {
                if (len > t[p]) {
                    int tmp = t[p];
                    t[p] = len;
                    len = tmp;
                }
            }
            i = j;
        }
        int best = -1;
        for (int[] t : top) {
            int[] candidates = {t[0] - 2, Math.min(t[0] - 1, t[1]), t[2]};
            for (int k : candidates) {
                if (k >= 1) best = Math.max(best, k);
            }
        }
        return best;
    }
}
