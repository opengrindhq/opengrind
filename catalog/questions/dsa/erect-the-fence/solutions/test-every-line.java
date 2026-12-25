class Solution {
    public List<List<Integer>> outerTrees(int[][] trees) {
        int[][] pts = trees;
        List<List<Integer>> fence = new ArrayList<>();
        if (pts.length == 1) {
            fence.add(Arrays.asList(pts[0][0], pts[0][1]));
            return fence;
        }

        for (int[] p : pts) {
            for (int[] q : pts) {
                if (q == p) continue;
                int dx = q[0] - p[0], dy = q[1] - p[1];
                // Above 0: r is left of the line from p to q. Below 0: right of it. 0: on it.
                int[] sides = new int[pts.length];
                for (int i = 0; i < pts.length; i++) {
                    int[] r = pts[i];
                    sides[i] = dx * (r[1] - p[1]) - dy * (r[0] - p[0]);
                }
                int lowest = Arrays.stream(sides).min().getAsInt();
                int highest = Arrays.stream(sides).max().getAsInt();
                // p is on the fence if no two trees are on opposite sides of the line.
                if (lowest >= 0 || highest <= 0) {
                    fence.add(Arrays.asList(p[0], p[1]));
                    break;
                }
            }
        }
        return fence;
    }
}
