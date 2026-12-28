class Solution {
    public int maxScore(int[] nums) {
        int n = nums.length;
        int[] ascending = nums.clone();
        Arrays.sort(ascending);
        int[] order = new int[n];
        for (int i = 0; i < n; i++) order[i] = ascending[n - 1 - i];
        long total = 0;
        int score = 0;
        for (int x : order) {
            total += x;
            if (total > 0) score++;
        }
        return score;
    }
}
