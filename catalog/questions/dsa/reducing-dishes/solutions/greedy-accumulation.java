import java.util.Arrays;

class Solution {
    public int maxSatisfaction(int[] satisfaction) {
        Arrays.sort(satisfaction);
        int runningSum = 0;
        int total = 0;
        for (int i = satisfaction.length - 1; i >= 0; i--) {
            int score = satisfaction[i];
            if (runningSum + score <= 0) {
                break;
            }
            runningSum += score;
            total += runningSum;
        }
        return total;
    }
}
