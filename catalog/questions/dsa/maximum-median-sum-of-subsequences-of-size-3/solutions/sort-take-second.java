class Solution {
    public long maxMedianSum(int[] nums) {
        int[] a = nums.clone();
        Arrays.sort(a);
        int n = a.length;
        long total = 0;
        for (int i = 0; i < n / 3; i++) {
            total += a[n - 2 - 2 * i];
        }
        return total;
    }
}
