class Solution {
    public int threeSumClosest(int[] nums, int target) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        int best = values[0] + values[1] + values[2];
        int bestGap = Math.abs(best - target);
        for (int i = 0; i + 2 < n; i++) {
            int left = i + 1, right = n - 1;
            while (left < right) {
                int total = values[i] + values[left] + values[right];
                int gap = Math.abs(total - target);
                if (gap < bestGap) {
                    best = total;
                    bestGap = gap;
                }
                if (total < target) {
                    left++;
                } else if (total > target) {
                    right--;
                } else {
                    return total;
                }
            }
        }
        return best;
    }
}
