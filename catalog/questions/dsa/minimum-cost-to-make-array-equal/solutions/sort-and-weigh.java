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
            running += cost[i];  // the prices at or below this value
            long above = total - running;  // the prices above it
            // One step up would cost `running` more and save `above`.
            if (running >= above) {
                target = nums[i];
                break;
            }
        }
        long answer = 0;
        for (int i = 0; i < n; i++) {
            long distance = Math.abs(nums[i] - target);
            long piece = cost[i] * distance;
            answer += piece;
        }
        return answer;
    }
}
