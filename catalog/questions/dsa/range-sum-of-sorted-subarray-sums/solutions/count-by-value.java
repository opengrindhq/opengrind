class Solution {
    public int rangeSum(int[] nums, int n, int left, int right) {
        final long MOD = 1_000_000_007L;
        int largest = 0; // no piece adds up to more than the whole array
        for (int x : nums) largest += x;
        long[] count = new long[largest + 1];
        for (int i = 0; i < n; i++) {
            int total = 0;
            for (int j = i; j < n; j++) {
                total += nums[j];
                count[total]++;
            }
        }
        // Walk the values in order. Value v fills positions first to last of the sorted list.
        long seen = 0, answer = 0;
        for (int v = 1; v <= largest; v++) {
            long c = count[v];
            if (c == 0) continue;
            long first = seen + 1;
            long last = seen + c;
            long lo = Math.max(first, (long) left);
            long hi = Math.min(last, (long) right);
            if (lo <= hi) {
                long inside = hi - lo + 1;
                answer += v * inside;
            }
            seen = last;
        }
        return (int) (answer % MOD);
    }
}
