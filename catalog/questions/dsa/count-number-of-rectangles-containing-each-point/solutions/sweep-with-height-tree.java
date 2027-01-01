class Solution {
    public int[] countRectangles(int[][] rectangles, int[][] points) {
        final int top = 100;  // heights are at most 100
        int[] tree = new int[top + 1];  // a Fenwick tree: how many added rectangles have each height

        Integer[] byLength = new Integer[rectangles.length];
        for (int i = 0; i < byLength.length; i++) byLength[i] = i;
        Arrays.sort(byLength, (a, b) -> rectangles[b][0] - rectangles[a][0]);
        Integer[] byX = new Integer[points.length];
        for (int j = 0; j < byX.length; j++) byX[j] = j;
        Arrays.sort(byX, (a, b) -> points[b][0] - points[a][0]);

        int[] result = new int[points.length];
        int k = 0, joined = 0;
        for (int j : byX) {
            int x = points[j][0], y = points[j][1];
            while (k < byLength.length && rectangles[byLength[k]][0] >= x) {
                for (int h = rectangles[byLength[k]][1]; h <= top; h += h & -h) tree[h]++;
                joined++;
                k++;
            }
            int lower = 0;  // joined, but below the point's y
            for (int p = y - 1; p > 0; p -= p & -p) lower += tree[p];
            result[j] = joined - lower;
        }
        return result;
    }
}
