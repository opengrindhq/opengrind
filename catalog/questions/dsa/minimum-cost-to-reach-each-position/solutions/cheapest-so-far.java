class Solution {
    public int[] minCosts(int[] cost) {
        int[] answer = new int[cost.length];
        int best = cost[0];
        for (int i = 0; i < cost.length; i++) {
            best = Math.min(best, cost[i]);
            answer[i] = best;
        }
        return answer;
    }
}
