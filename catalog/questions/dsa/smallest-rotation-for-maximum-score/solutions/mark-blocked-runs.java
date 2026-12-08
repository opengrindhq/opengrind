class Solution {
    public int bestRotation(int[] nums) {
        int n = nums.length;
        int[] marks = new int[n + 1];
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            if (value == 0) continue;
            int start = (i - value + 1 + n) % n;
            if (start <= i) {
                marks[start]++;
                marks[i + 1]--;
            } else {
                marks[start]++;
                marks[n]--;
                marks[0]++;
                marks[i + 1]--;
            }
        }
        int spoiled = 0, bestK = 0, fewest = Integer.MAX_VALUE;
        for (int k = 0; k < n; k++) {
            spoiled += marks[k];
            if (spoiled < fewest) {
                fewest = spoiled;
                bestK = k;
            }
        }
        return bestK;
    }
}
