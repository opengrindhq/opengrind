import java.util.HashSet;
import java.util.Set;

class Solution {
    public int lowestCommonAncestor(int[] parent, int p, int q) {
        Set<Integer> seen = new HashSet<>();
        while (p != -1) {
            seen.add(p);
            p = parent[p];
        }
        while (!seen.contains(q)) {
            q = parent[q];
        }
        return q;
    }
}
