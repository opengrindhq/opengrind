import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countBalls(int lowLimit, int highLimit) {
        int balls = highLimit - lowLimit + 1;
        int placed = 0;
        int best = 0;
        int box = 0;
        while (placed < balls) {
            box++;
            List<Integer> inside = new ArrayList<>();
            for (int ball = lowLimit; ball <= highLimit; ball++) {
                int total = 0;
                for (int number = ball; number > 0; number /= 10) {
                    total += number % 10;
                }
                if (total == box) inside.add(ball);
            }
            int count = inside.size();
            placed += count;
            best = Math.max(best, count);
        }
        return best;
    }
}
