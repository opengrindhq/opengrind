class Solution {
    public int maxScoreSightseeingPair(int[] values) {
        int bestLeft = Math.max(values[0], values[1] + 1);
        int answer = values[0] + values[1] - 1;
        for (int j = 2; j < values.length; j++) {
            answer = Math.max(answer, bestLeft + values[j] - j);
            bestLeft = Math.max(bestLeft, values[j] + j);
        }
        return answer;
    }
}
