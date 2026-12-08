class Solution {
    public int[] findSmallestSetOfVertices(int n, int[][] edges) {
        int[] arrowsIn = new int[n];
        for (int[] e : edges) arrowsIn[e[1]]++;
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (arrowsIn[v] == 0) count++;
        }
        int[] starts = new int[count];
        int k = 0;
        for (int v = 0; v < n; v++) {
            if (arrowsIn[v] == 0) starts[k++] = v;
        }
        return starts;
    }
}
