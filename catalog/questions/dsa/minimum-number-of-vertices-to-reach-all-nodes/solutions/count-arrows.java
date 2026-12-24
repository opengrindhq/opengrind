import java.util.*;

class Solution {
    public int[] findSmallestSetOfVertices(int n, int[][] edges) {
        int[] arrowsIn = new int[n];
        for (int[] e : edges) {
            int v = e[1];
            arrowsIn[v]++;
        }
        List<Integer> starts = new ArrayList<>();
        for (int node = 0; node < n; node++) {
            if (arrowsIn[node] == 0) starts.add(node);
        }
        return starts.stream().mapToInt(Integer::intValue).toArray();
    }
}
