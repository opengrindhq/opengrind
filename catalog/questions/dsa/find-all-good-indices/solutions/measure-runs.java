class Solution {
    public int[] goodIndices(int[] nums, int k) {
        int n = nums.length;
        // dec[p]: length of the non-increasing run that ends at position p.
        // inc[p]: length of the non-decreasing run that starts at position p.
        int[] dec = new int[n], inc = new int[n];
        Arrays.fill(dec, 1);
        Arrays.fill(inc, 1);
        for (int p = 1; p < n; p++) {
            int q = p - 1;
            if (nums[q] >= nums[p]) dec[p] = dec[q] + 1;
        }
        for (int p = n - 2; p >= 0; p--) {
            int q = p + 1;
            if (nums[p] <= nums[q]) inc[p] = inc[q] + 1;
        }
        List<Integer> out = new ArrayList<>();
        for (int i = k; i < n - k; i++) {
            int before = dec[i - 1], after = inc[i + 1];
            if (before >= k && after >= k) out.add(i);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
