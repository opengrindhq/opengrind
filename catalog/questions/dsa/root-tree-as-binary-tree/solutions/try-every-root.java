import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int findRoot(int n, int[][] edges) {
        List<List<Integer>> links = new ArrayList<>();
        for (int i = 0; i < n; i++) links.add(new ArrayList<>());
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            links.get(a).add(b);
            links.get(b).add(a);
        }
        for (int root = 0; root < n; root++) {
            int[] parent = new int[n];
            Arrays.fill(parent, -1);
            int[] children = new int[n];
            int most = 0;
            List<Integer> order = new ArrayList<>();
            order.add(root);
            for (int i = 0; i < order.size(); i++) {
                int node = order.get(i);
                List<Integer> kids = new ArrayList<>();
                for (int other : links.get(node)) {
                    if (other != parent[node]) kids.add(other);
                }
                children[node] = kids.size();
                most = Math.max(most, children[node]);
                for (int kid : kids) {
                    parent[kid] = node;
                    order.add(kid);
                }
            }
            if (most <= 2) return root;
        }
        return -1;
    }
}
