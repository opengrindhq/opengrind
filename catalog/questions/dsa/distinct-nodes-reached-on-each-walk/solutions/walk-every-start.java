import java.util.HashSet;
import java.util.Set;

class Solution {
    public int[] countVisitedNodes(int[] edges) {
        int[] answer = new int[edges.length];
        for (int start = 0; start < edges.length; start++) {
            Set<Integer> seen = new HashSet<>();
            int node = start;
            while (!seen.contains(node)) {
                seen.add(node);
                node = edges[node];
            }
            answer[start] = seen.size();
        }
        return answer;
    }
}
