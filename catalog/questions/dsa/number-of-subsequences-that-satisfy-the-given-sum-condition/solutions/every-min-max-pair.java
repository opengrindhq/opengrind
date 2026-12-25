class Solution {
    public int numSubseq(int[] nums, int target) {
        final long MOD = 1000000007L;
        int[] a = nums.clone();
        Arrays.sort(a);
        int n = a.length;
        long[] power = new long[n + 1];
        power[0] = 1;
        for (int i = 1; i <= n; i++) {
            power[i] = power[i - 1] * 2 % MOD;
        }
        long count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                int ends = a[i] + a[j];
                if (ends > target) break;
                long added = 1;
                if (i < j) {
                    int between = j - i - 1;
                    added = power[between];
                }
                count = (count + added) % MOD;
            }
        }
        return (int) count;
    }
}
