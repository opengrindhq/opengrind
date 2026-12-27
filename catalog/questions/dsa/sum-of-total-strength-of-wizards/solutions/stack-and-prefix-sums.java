class Solution {
    public int totalStrength(int[] strength) {
        final long MOD = 1_000_000_007L;
        int n = strength.length;
        // pre[k] is the sum of the first k strengths. pp[k] is the sum of pre[0] through pre[k - 1].
        long[] pre = new long[n + 1];
        long[] pp = new long[n + 2];
        for (int k = 0; k < n; k++) pre[k + 1] = (pre[k] + strength[k]) % MOD;
        for (int j = 0; j <= n; j++) pp[j + 1] = (pp[j] + pre[j]) % MOD;

        // left[i]: the nearest strictly weaker wizard on the left, or -1.
        // right[i]: the nearest weaker or equal wizard on the right, or n. Ties stop one side only,
        // so a run with two equal weakest wizards belongs to the rightmost of them.
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(right, n);
        ArrayDeque<Integer> stack = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            while (!stack.isEmpty() && strength[stack.peek()] >= strength[i]) {
                int closed = stack.pop();
                right[closed] = i;
            }
            left[i] = stack.isEmpty() ? -1 : stack.peek();
            stack.push(i);
        }

        long total = 0;
        for (int w = 0; w < n; w++) {
            int before = left[w], after = right[w];
            long starts = w - before;
            long ends = after - w;
            // A run from a to b has the sum pre[b + 1] - pre[a]. Wizard w owns every run with
            // before < a <= w <= b < after, so each end counts once per start, and each start once per end.
            // Adding MOD keeps a difference of two remainders from going below zero.
            long endSum = (pp[after + 1] - pp[w + 1] + MOD) % MOD;
            long startSum = (pp[w + 1] - pp[before + 1] + MOD) % MOD;
            long blockSum = ((starts * endSum - ends * startSum) % MOD + MOD) % MOD;
            long added = strength[w] * blockSum % MOD;
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
