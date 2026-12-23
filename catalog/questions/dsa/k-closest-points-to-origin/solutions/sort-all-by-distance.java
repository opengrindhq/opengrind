import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public List<List<Integer>> kClosest(int[][] points, int k) {
        int[][] ranked = points.clone();
        Arrays.sort(ranked, (a, b) -> Integer.compare(a[0] * a[0] + a[1] * a[1], b[0] * b[0] + b[1] * b[1]));
        List<List<Integer>> answer = new ArrayList<>();
        for (int i = 0; i < k; i++) {
            answer.add(Arrays.asList(ranked[i][0], ranked[i][1]));
        }
        return answer;
    }
}
