class Solution {
    public int maxValue(int[] nums, int k) {
        int n = nums.length;
        boolean[][] left = reachable(nums, k);
        int[] rev = new int[n];
        for (int i = 0; i < n; i++) rev[i] = nums[n - 1 - i];
        boolean[][] right = reachable(rev, k);
        int best = 0;
        for (int p = 0; p + 1 < n; p++) {
            boolean[] aSet = left[p];
            boolean[] bSet = right[n - p - 2];
            for (int a = 0; a < 128; a++) {
                if (!aSet[a]) continue;
                for (int b = 0; b < 128; b++)
                    if (bSet[b]) best = Math.max(best, a ^ b);
            }
        }
        return best;
    }

    // out[i][v] is true when some k elements chosen from seq[0..i] have OR v.
    private static boolean[][] reachable(int[] seq, int k) {
        boolean[][] reach = new boolean[k + 1][128];
        reach[0][0] = true;
        boolean[][] out = new boolean[seq.length][];
        for (int i = 0; i < seq.length; i++) {
            int x = seq[i];
            for (int c = k; c >= 1; c--)
                for (int v = 0; v < 128; v++)
                    if (reach[c - 1][v]) reach[c][v | x] = true;
            out[i] = reach[k].clone();
        }
        return out;
    }
}
