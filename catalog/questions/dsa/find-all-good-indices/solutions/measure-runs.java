class Solution {
    public int[] goodIndices(int[] nums, int k) {
        int n = nums.length;
        // dec[end]: length of the non-increasing run that ends at position end.
        // inc[start]: length of the non-decreasing run that starts at position start.
        int[] dec = new int[n], inc = new int[n];
        Arrays.fill(dec, 1);
        Arrays.fill(inc, 1);
        for (int end = 1; end < n; end++) {
            int prev = end - 1;
            if (nums[prev] >= nums[end]) dec[end] = dec[prev] + 1;
        }
        for (int start = n - 2; start >= 0; start--) {
            int nxt = start + 1;
            if (nums[start] <= nums[nxt]) inc[start] = inc[nxt] + 1;
        }
        List<Integer> out = new ArrayList<>();
        for (int i = k; i < n - k; i++) {
            int before = dec[i - 1], after = inc[i + 1];
            if (before >= k && after >= k) out.add(i);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
