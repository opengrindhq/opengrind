class Solution {
    public int countBalls(int lowLimit, int highLimit) {
        int[] boxes = new int[64];
        int best = 0;
        for (int ball = lowLimit; ball <= highLimit; ball++) {
            int total = 0;
            for (int number = ball; number > 0; number /= 10) {
                total += number % 10;
            }
            boxes[total]++;
            best = Math.max(best, boxes[total]);
        }
        return best;
    }
}
