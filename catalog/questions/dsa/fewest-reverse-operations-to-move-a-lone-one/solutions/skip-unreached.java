class Solution {
    // skip[parity][index] points at the next index that may still be unreached (cell = 2 * index + parity).
    private int[][] skip;

    private int findFree(int par, int i) {
        int[] arr = skip[par];
        int root = i;
        while (arr[root] != root) root = arr[root];
        while (arr[i] != root) {  // path compression
            int nextI = arr[i];
            arr[i] = root;
            i = nextI;
        }
        return root;
    }

    private void take(int cell) {
        skip[cell % 2][cell / 2] = cell / 2 + 1;
    }

    public int[] minReverseOperations(int n, int p, int[] banned, int k) {
        skip = new int[2][];
        skip[0] = new int[(n + 1) / 2 + 1];
        skip[1] = new int[n / 2 + 1];
        for (int i = 0; i < skip[0].length; i++) skip[0][i] = i;
        for (int i = 0; i < skip[1].length; i++) skip[1][i] = i;
        for (int c : banned) take(c);
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[p] = 0;
        take(p);
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = p;
        while (head < tail) {
            int q = order[head++];
            int moves = dist[q] + 1;
            int lo = Math.max(0, q - k + 1);
            int hi = Math.min(q, n - k);
            int par = Math.floorMod(k - 1 - q, 2);
            int first = 2 * lo + k - 1 - q;
            int last = 2 * hi + k - 1 - q;
            int firstIdx = (first - par) / 2;
            int lastIdx = (last - par) / 2;
            int j = findFree(par, firstIdx);
            while (j <= lastIdx) {
                int cell = 2 * j + par;
                dist[cell] = moves;
                order[tail++] = cell;
                take(cell);
                int after = j + 1;
                j = findFree(par, after);
            }
        }
        return dist;
    }
}
