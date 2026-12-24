class Solution {
    public int numPairsDivisibleBy60(int[] time) {
        int total = 0;
        for (int i = 0; i < time.length - 1; i++) {
            for (int j = i + 1; j < time.length; j++) {
                int combined = time[i] + time[j];
                int over = combined % 60;  // seconds past the last whole minute
                if (over == 0) total++;
            }
        }
        return total;
    }
}
