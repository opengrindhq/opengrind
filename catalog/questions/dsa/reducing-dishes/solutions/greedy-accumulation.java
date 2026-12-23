import java.util.Arrays;

class Solution {
    public int maxSatisfaction(int[] satisfaction) {
        Arrays.sort(satisfaction);
        int runningSum = 0;
        int total = 0;
        for (int i = satisfaction.length - 1; i >= 0; i--) {
            int score = satisfaction[i];
            // What the total gains if this dish is served before all the chosen ones.
            int newSum = runningSum + score;
            if (newSum <= 0) {
                break;
            }
            runningSum = newSum;
            total += runningSum;
        }
        return total;
    }
}
