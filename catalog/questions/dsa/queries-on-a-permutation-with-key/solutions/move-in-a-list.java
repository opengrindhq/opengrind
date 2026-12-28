import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] processQueries(int[] queries, int m) {
        List<Integer> order = new ArrayList<>();
        for (int v = 1; v <= m; v++) order.add(v);
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int v = queries[k];
            int i = order.indexOf(v);
            answers[k] = i;
            order.remove(i);
            order.add(0, v);
        }
        return answers;
    }
}
