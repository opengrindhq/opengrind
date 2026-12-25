import java.util.HashMap;
import java.util.Map;

class Solution {
    public int findCenter(int[][] edges) {
        Map<Integer, Integer> degree = new HashMap<>();
        for (int[] edge : edges) {
            int u = edge[0], v = edge[1];
            int uCount = degree.getOrDefault(u, 0) + 1;
            int vCount = degree.getOrDefault(v, 0) + 1;
            degree.put(u, uCount);
            degree.put(v, vCount);
        }
        int center = edges[0][0];
        for (int node : degree.keySet()) {
            if (degree.get(node) > degree.get(center)) center = node;
        }
        return center;
    }
}
