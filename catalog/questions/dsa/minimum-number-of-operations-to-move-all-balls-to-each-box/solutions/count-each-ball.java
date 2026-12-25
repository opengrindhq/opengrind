import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] minOperations(String boxes) {
        int n = boxes.length();
        List<Integer> balls = new ArrayList<>();
        for (int j = 0; j < n; j++) {
            if (boxes.charAt(j) == '1') balls.add(j);
        }
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            // How far each ball walks to reach box i.
            int[] walks = new int[balls.size()];
            for (int k = 0; k < walks.length; k++) walks[k] = Math.abs(i - balls.get(k));
            int cost = 0;
            for (int walk : walks) cost += walk;
            answer[i] = cost;
        }
        return answer;
    }
}
