class Solution {
    private static final long MOD = 1_000_000_007L;

    public int maximumScore(int[] nums, int k) {
        int n = nums.length;
        int top = 1;
        for (int v : nums) top = Math.max(top, v);
        int[] omega = new int[top + 1];
        for (int p = 2; p <= top; p++)
            if (omega[p] == 0)
                for (int m = p; m <= top; m += p) omega[m]++;

        int[] score = new int[n];
        for (int i = 0; i < n; i++) score[i] = omega[nums[i]];

        int[] left = new int[n];
        int[] right = new int[n];
        int[] st = new int[n];
        int sp = 0;
        for (int i = 0; i < n; i++) {
            while (sp > 0 && score[st[sp - 1]] < score[i]) sp--;
            int before = sp == 0 ? -1 : st[sp - 1];
            left[i] = before;
            st[sp++] = i;
        }
        sp = 0;
        for (int i = n - 1; i >= 0; i--) {
            while (sp > 0 && score[st[sp - 1]] <= score[i]) sp--;
            int after = sp == 0 ? n : st[sp - 1];
            right[i] = after;
            st[sp++] = i;
        }

        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> nums[b] - nums[a]);

        long result = 1;
        long remaining = k;
        for (int i : order) {
            if (remaining == 0) break;
            long blocks = (long) (i - left[i]) * (right[i] - i);
            long take = Math.min(remaining, blocks);
            result = result * power(nums[i], take) % MOD;
            remaining -= take;
        }
        return (int) result;
    }

    private long power(long base, long exp) {
        long r = 1;
        long b = base % MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) r = r * b % MOD;
            b = b * b % MOD;
            exp >>= 1;
        }
        return r;
    }
}
