class Solution {
    public long minCost(int[] nums, int[] cost) {
        int n = nums.length;
        Integer[] order = new Integer[n];
        long total = 0;
        for (int i = 0; i < n; i++) {
            order[i] = i;
            total += cost[i];
        }
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        long running = 0;
        long target = nums[order[0]];
        for (int i : order) {
            running += cost[i];
            if (2 * running >= total) {
                target = nums[i];
                break;
            }
        }
        long answer = 0;
        for (int i = 0; i < n; i++) {
            answer += (long) cost[i] * Math.abs(nums[i] - target);
        }
        return answer;
    }
}
