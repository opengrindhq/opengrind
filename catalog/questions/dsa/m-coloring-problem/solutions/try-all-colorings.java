class Solution {
    public boolean canColor(int n, int[][] edges, int m) {
        int[] color = new int[n]; // color[v] is the color of vertex v
        while (true) {
            boolean clash = false;
            for (int[] e : edges) {
                if (color[e[0]] == color[e[1]]) {
                    clash = true;
                    break;
                }
            }
            if (!clash) return true;
            // The next coloring: count up, with the last vertex changing fastest.
            int v = n - 1;
            while (v >= 0 && color[v] == m - 1) color[v--] = 0;
            if (v < 0) return false;
            color[v]++;
        }
    }
}
