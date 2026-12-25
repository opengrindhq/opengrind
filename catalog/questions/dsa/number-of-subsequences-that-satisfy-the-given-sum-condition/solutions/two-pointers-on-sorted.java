class Solution {
    public int numSubseq(int[] nums, int target) {
        final long MOD = 1000000007L;
        int[] a = nums.clone();
        Arrays.sort(a);
        int n = a.length;
        long[] power = new long[n];
        power[0] = 1;
        for (int i = 1; i < n; i++) {
            power[i] = power[i - 1] * 2 % MOD;
        }
        long count = 0;
        int left = 0, right = n - 1;
        while (left <= right) {
            int smallest = a[left];
            int largest = a[right];
            int ends = smallest + largest;
            if (ends <= target) {
                int span = right - left;
                long added = power[span];
                count = (count + added) % MOD;
                left++;
            } else {
                right--;
            }
        }
        return (int) count;
    }
}
