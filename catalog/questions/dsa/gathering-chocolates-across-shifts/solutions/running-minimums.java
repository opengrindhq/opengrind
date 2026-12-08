class Solution {
    public long minCost(int[] nums, int x) {
        int n = nums.length;
        long[] best = new long[n];
        long answer = 0;
        for (int i = 0; i < n; i++) {
            best[i] = nums[i];
            answer += nums[i];
        }
        for (int k = 1; k < n; k++) {
            // After k shifts, kind i sits on the chocolate that started at position (i - k) mod n.
            for (int i = 0; i < n; i++) {
                best[i] = Math.min(best[i], nums[(i - k + n) % n]);
            }
            long total = (long) k * x;
            for (int i = 0; i < n; i++) {
                total += best[i];
            }
            answer = Math.min(answer, total);
        }
        return answer;
    }
}
