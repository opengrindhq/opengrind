import java.util.ArrayList;
import java.util.List;

class Solution {
    public int calculateScore(String[] instructions, int[] values) {
        int n = instructions.length;
        List<Integer> ran = new ArrayList<>();
        int score = 0;
        int i = 0;
        while (i >= 0 && i < n) {
            int looks = 0;
            boolean repeat = false;
            for (int old : ran) {
                looks++;
                if (old == i) {
                    repeat = true;
                    break;
                }
            }
            if (repeat) break;
            ran.add(i);
            String action = instructions[i];
            int value = values[i];
            if (action.equals("add")) {
                score += value;
                i++;
            } else {
                i += value;
            }
        }
        return score;
    }
}
