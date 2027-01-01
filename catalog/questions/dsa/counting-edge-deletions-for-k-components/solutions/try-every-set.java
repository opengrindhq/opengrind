import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countEdgeDeletions(int n, int k, int m) {
        List<int[]> edges = new ArrayList<>();
        for (int a = 1; a <= n; a++) {
            for (int b = a + 1; b <= n; b++) {
                edges.add(new int[] {a, b});
            }
        }
        // Each mask is one set of deleted edges: bit i says whether edge i goes.
        // More than 62 edges would never finish, so the mask needn't hold them.
        long sets = 1L << Math.min(edges.size(), 62);
        long count = 0;
        for (long mask = 0; mask < sets; mask++) {
            List<int[]> kept = new ArrayList<>();
            for (int i = 0; i < edges.size(); i++) {
                if (i > 62 || (mask >> i & 1) == 0) {
                    kept.add(edges.get(i));
                }
            }
            int deleted = edges.size() - kept.size();
            int[] label = new int[n + 1];
            for (int v = 0; v <= n; v++) {
                label[v] = v;
            }
            int pieces = n;
            for (int[] edge : kept) {
                int old = label[edge[1]];
                int fresh = label[edge[0]];
                if (old != fresh) {
                    for (int v = 0; v <= n; v++) {
                        if (label[v] == old) {
                            label[v] = fresh;
                        }
                    }
                    pieces--;
                }
            }
            if (pieces == k && deleted > 0) {
                count++;
            }
        }
        return (int) (count % m);
    }
}
