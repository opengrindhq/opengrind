class Solution {
    public long goodTriplets(int[] nums1, int[] nums2) {
        int n = nums1.length;
        int[] pos2 = new int[n];
        for (int i = 0; i < n; i++) pos2[nums2[i]] = i;
        int[] tree = new int[n + 1];
        long total = 0;
        for (int i = 0; i < n; i++) {
            int p = pos2[nums1[i]];
            long left = 0;
            for (int j = p; j > 0; j -= j & -j) left += tree[j];
            long right = (n - 1 - p) - (i - left);
            total += left * right;
            for (int j = p + 1; j <= n; j += j & -j) tree[j]++;
        }
        return total;
    }
}
