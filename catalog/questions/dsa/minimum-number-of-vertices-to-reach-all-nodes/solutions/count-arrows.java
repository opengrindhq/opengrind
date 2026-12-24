import java.util.*;

class Solution {
    public int[] findSmallestSetOfVertices(int n, int[][] edges) {
        int[] arrowsIn = new int[n];
        for (int[] e : edges) {
            int v = e[1];
            arrowsIn[v]++;
        }
        List<Integer> starts = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            if (arrowsIn[v] == 0) starts.add(v);
        }
        return starts.stream().mapToInt(Integer::intValue).toArray();
    }
}
