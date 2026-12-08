class Solution {
    public List<List<Integer>> outerTrees(int[][] trees) {
        int n = trees.length;
        int[][] pts = new int[n][];
        for (int i = 0; i < n; i++) pts[i] = trees[i].clone();
        Arrays.sort(pts, (a, b) -> a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);
        int[][] backwards = new int[n][];
        for (int i = 0; i < n; i++) backwards[i] = pts[n - 1 - i];

        Set<List<Integer>> fence = new LinkedHashSet<>();
        for (int[] p : chain(pts)) fence.add(Arrays.asList(p[0], p[1]));
        for (int[] p : chain(backwards)) fence.add(Arrays.asList(p[0], p[1]));
        return new ArrayList<>(fence);
    }

    private List<int[]> chain(int[][] points) {
        List<int[]> hull = new ArrayList<>();
        for (int[] p : points) {
            // Only clockwise turns are popped, so trees on a straight side stay on the fence.
            while (hull.size() >= 2 && cross(hull.get(hull.size() - 2), hull.get(hull.size() - 1), p) < 0) {
                hull.remove(hull.size() - 1);
            }
            hull.add(p);
        }
        return hull;
    }

    private long cross(int[] o, int[] a, int[] b) {
        return (long) (a[0] - o[0]) * (b[1] - o[1]) - (long) (a[1] - o[1]) * (b[0] - o[0]);
    }
}
