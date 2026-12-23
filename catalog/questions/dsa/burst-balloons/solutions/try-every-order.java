class Solution {
    public int maxCoins(int[] nums) {
        return solve(nums);
    }

    private int solve(int[] items) {
        if (items.length == 0) {
            return 0;
        }
        int top = 0;
        for (int i = 0; i < items.length; i++) {
            int balloon = items[i];
            int left = i > 0 ? items[i - 1] : 1;
            int right = i + 1 < items.length ? items[i + 1] : 1;
            int burst = left * balloon * right;
            int[] rest = new int[items.length - 1];
            for (int j = 0; j < rest.length; j++) {
                rest[j] = j < i ? items[j] : items[j + 1];
            }
            int after = solve(rest);
            int total = burst + after;
            top = Math.max(top, total);
        }
        return top;
    }
}
