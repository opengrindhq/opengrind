class Solution {
    public int[] goodIndices(int[] nums, int k) {
        int n = nums.length;
        int[] dec = new int[n], inc = new int[n];
        Arrays.fill(dec, 1);
        Arrays.fill(inc, 1);
        for (int p = 1; p < n; p++) {
            if (nums[p - 1] >= nums[p]) dec[p] = dec[p - 1] + 1;
        }
        for (int p = n - 2; p >= 0; p--) {
            if (nums[p] <= nums[p + 1]) inc[p] = inc[p + 1] + 1;
        }
        List<Integer> out = new ArrayList<>();
        for (int i = k; i < n - k; i++) {
            if (dec[i - 1] >= k && inc[i + 1] >= k) out.add(i);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
