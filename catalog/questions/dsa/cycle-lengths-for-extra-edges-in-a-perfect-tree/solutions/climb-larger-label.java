class Solution {
    public int[] cycleLengthQueries(int n, int[][] queries) {
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1];
            int edges = 0;
            while (a != b) {
                int larger = a > b ? a : b;
                int parent = larger / 2;
                if (a > b) a = parent;
                else b = parent;
                edges++;
            }
            int length = edges + 1;
            out[i] = length;
        }
        return out;
    }
}
