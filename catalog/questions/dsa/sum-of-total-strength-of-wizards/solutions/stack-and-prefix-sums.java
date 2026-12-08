class Solution {
    public int totalStrength(int[] strength) {
        final long MOD = 1_000_000_007L;
        int n = strength.length;
        // pre[k] is the sum of the first k strengths; pp[k] is the sum of pre[0] through pre[k - 1].
        long[] pre = new long[n + 1];
        long[] pp = new long[n + 2];
        for (int k = 0; k < n; k++) pre[k + 1] = (pre[k] + strength[k]) % MOD;
        for (int k = 0; k <= n; k++) pp[k + 1] = (pp[k] + pre[k]) % MOD;

        // left: nearest strictly weaker wizard on the left, or -1. right: nearest weaker or equal one on the right, or n.
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(right, n);
        ArrayDeque<Integer> open = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            while (!open.isEmpty() && strength[open.peek()] >= strength[i]) {
                right[open.pop()] = i;
            }
            left[i] = open.isEmpty() ? -1 : open.peek();
            open.push(i);
        }

        long total = 0;
        for (int i = 0; i < n; i++) {
            int l = left[i], r = right[i];
            long countLeft = i - l, countRight = r - i;
            long ends = ((pp[r + 1] - pp[i + 1]) % MOD + MOD) % MOD;
            long starts = ((pp[i + 1] - pp[l + 1]) % MOD + MOD) % MOD;
            long spread = ((countLeft * ends - countRight * starts) % MOD + MOD) % MOD;
            total = (total + strength[i] * spread) % MOD;
        }
        return (int) total;
    }
}
