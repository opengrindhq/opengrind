class Solution {
    public int rangeSum(int[] nums, int n, int left, int right) {
        final long MOD = 1_000_000_007L;
        int total = 0;
        for (int x : nums) total += x;
        long[] count = new long[total + 1];
        for (int i = 0; i < n; i++) {
            int sum = 0;
            for (int j = i; j < n; j++) {
                sum += nums[j];
                count[sum]++;
            }
        }
        // Value v fills the positions seen+1 .. seen+c in the sorted list.
        long seen = 0, answer = 0;
        for (int v = 1; v <= total; v++) {
            long c = count[v];
            if (c == 0) continue;
            long lo = Math.max(seen + 1, (long) left);
            long hi = Math.min(seen + c, (long) right);
            if (lo <= hi) answer += (long) v * (hi - lo + 1);
            seen += c;
        }
        return (int) (answer % MOD);
    }
}
