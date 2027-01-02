class Solution {
    public int minimumTime(int[] nums1, int[] nums2, int x) {
        int n = nums1.length;
        long startTotal = 0;
        for (int value : nums1) startTotal += value;
        if (startTotal <= x) return 0;
        List<int[]> plans = new ArrayList<>();  // the values each plan so far leaves
        plans.add(nums1.clone());
        for (int second = 1; second <= n; second++) {
            List<int[]> longer = new ArrayList<>();
            for (int[] values : plans) {
                int[] grown = values.clone();
                for (int i = 0; i < n; i++) grown[i] += nums2[i];
                for (int pick = 0; pick < n; pick++) {
                    int[] left = grown.clone();
                    left[pick] = 0;
                    long total = 0;
                    for (int value : left) total += value;
                    if (total <= x) return second;
                    longer.add(left);
                }
            }
            plans = longer;
        }
        return -1;
    }
}
