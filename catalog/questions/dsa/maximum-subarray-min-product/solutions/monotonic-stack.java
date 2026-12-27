class Solution {
    public int maxSumMinProduct(int[] nums) {
        final long MOD = 1_000_000_007L;
        int n = nums.length;
        // prefix[p]: the sum of every value before position p.
        long[] prefix = new long[n + 1];
        for (int p = 0; p < n; p++) prefix[p + 1] = prefix[p] + nums[p];

        // left[i] and right[i]: how far nums[i] stretches each way before a smaller value stops it.
        int[] left = new int[n];
        int[] right = new int[n];
        int[] stack = new int[n];
        int size = 0; // how many positions are on the stack
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            while (size > 0 && nums[stack[size - 1]] >= value) size--;
            int before = size > 0 ? stack[size - 1] : -1;
            stack[size++] = i;
            int first = before + 1;
            left[i] = first;
        }

        size = 0;
        for (int i = n - 1; i >= 0; i--) {
            int value = nums[i];
            while (size > 0 && nums[stack[size - 1]] >= value) size--;
            int after = size > 0 ? stack[size - 1] : n;
            stack[size++] = i;
            int last = after - 1;
            right[i] = last;
        }

        long best = 0;
        for (int k = 0; k < n; k++) {
            long value = nums[k];
            int start = left[k];
            int end = right[k];
            long through = prefix[end + 1];
            long earlier = prefix[start];
            long total = through - earlier;
            long product = value * total;
            best = Math.max(best, product);
        }
        return (int) (best % MOD);
    }
}
