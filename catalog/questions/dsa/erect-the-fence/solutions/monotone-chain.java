class Solution {
    public List<List<Integer>> outerTrees(int[][] trees) {
        int n = trees.length;
        int[][] pts = trees.clone();
        Arrays.sort(pts, (a, b) -> a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);
        int[][] backwards = new int[n][];
        for (int i = 0; i < n; i++) backwards[i] = pts[n - 1 - i];

        List<int[]> lower = chain(pts);
        List<int[]> upper = chain(backwards);
        Set<List<Integer>> fence = new LinkedHashSet<>();
        for (int[] p : lower) fence.add(Arrays.asList(p[0], p[1]));
        for (int[] p : upper) fence.add(Arrays.asList(p[0], p[1]));
        return new ArrayList<>(fence);
    }

    private List<int[]> chain(int[][] points) {
        List<int[]> hull = new ArrayList<>();
        for (int[] p : points) {
            while (hull.size() >= 2) {
                int[] prev = hull.get(hull.size() - 2), last = hull.get(hull.size() - 1);
                int turn = cross(prev, last, p);
                // Only a right (clockwise) turn removes a tree, so trees on a straight side stay.
                if (turn >= 0) break;
                hull.remove(hull.size() - 1);
            }
            hull.add(p);
        }
        return hull;
    }

    private int cross(int[] o, int[] a, int[] b) {
        return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]);
    }
}
