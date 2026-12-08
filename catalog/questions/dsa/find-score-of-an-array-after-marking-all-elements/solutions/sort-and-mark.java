class Solution {
    public long findScore(int[] nums) {
        int n = nums.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> nums[a] != nums[b] ? Integer.compare(nums[a], nums[b]) : Integer.compare(a, b));
        boolean[] marked = new boolean[n];
        long score = 0;
        for (int i : order) {
            if (marked[i]) continue;
            score += nums[i];
            for (int j = Math.max(0, i - 1); j <= Math.min(n - 1, i + 1); j++) {
                marked[j] = true;
            }
        }
        return score;
    }
}
