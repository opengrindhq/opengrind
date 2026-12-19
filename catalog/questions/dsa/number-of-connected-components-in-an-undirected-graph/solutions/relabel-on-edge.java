import java.util.HashSet;
import java.util.Set;

class Solution {
    public int countComponents(int n, int[][] edges) {
        int[] label = new int[n];
        for (int i = 0; i < n; i++) label[i] = i;
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            int old = label[b], keep = label[a];
            if (old != keep) {
                for (int i = 0; i < n; i++) {
                    if (label[i] == old) {
                        label[i] = keep;
                    }
                }
            }
        }
        Set<Integer> distinct = new HashSet<>();
        for (int x : label) distinct.add(x);
        return distinct.size();
    }
}
