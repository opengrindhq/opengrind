import java.util.*;

class Solution {
    public List<List<Integer>> getSkyline(int[][] buildings) {
        List<List<Integer>> keys = new ArrayList<>();
        TreeSet<Integer> edges = new TreeSet<>();  // in order, each position once
        for (int[] b : buildings) {
            edges.add(b[0]);
            edges.add(b[1]);
        }
        for (int x : edges) {
            int height = 0;  // the ground, when nothing stands here
            for (int[] b : buildings) {
                // A building stands from its left edge up to, but not at, its right edge.
                boolean standing = b[0] <= x && x < b[1];
                if (standing) height = Math.max(height, b[2]);
            }
            if (keys.isEmpty() || keys.get(keys.size() - 1).get(1) != height) {
                keys.add(Arrays.asList(x, height));
            }
        }
        return keys;
    }
}
