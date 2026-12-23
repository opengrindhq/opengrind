class Solution {
    public int maxSumTwoNoOverlap(int[] nums, int firstLen, int secondLen) {
        int n = nums.length;
        int[] prefix = new int[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        int[][] orders = {{firstLen, secondLen}, {secondLen, firstLen}};
        int best = Integer.MIN_VALUE;
        for (int[] order : orders) {
            int a = order[0], b = order[1];
            int bestA = Integer.MIN_VALUE;
            for (int s = a; s <= n - b; s++) {
                int earlier = prefix[s] - prefix[s - a];
                bestA = Math.max(bestA, earlier);
                int later = prefix[s + b] - prefix[s];
                int total = bestA + later;
                best = Math.max(best, total);
            }
        }
        return best;
    }
}
