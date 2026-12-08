class Solution {
    public int[] sumPathMexP(int[] parent, int[] values) {
        int n = values.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = 0;
        for (int node = 0; node < n; node++) {
            if (parent[node] < 0) root = node;
            else children.get(parent[node]).add(node);
        }
        int[] bit = new int[n];
        for (int i = 0; i < n; i++) bit[i] = bitOf(values[i]);
        int[] order = new int[n];
        int tail = 0;
        order[tail++] = root;
        for (int head = 0; head < tail; head++)
            for (int c : children.get(order[head])) order[tail++] = c;
        int[][] down = new int[n][16];
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            down[u][bit[u]]++;
            for (int c : children.get(u))
                for (int m = 0; m < 16; m++)
                    down[u][m | bit[u]] += down[c][m];
        }
        int[][] out = new int[n][16];
        for (int k = 0; k < n; k++) {
            int p = order[k];
            List<Integer> kids = children.get(p);
            if (kids.isEmpty()) continue;
            int[] total = new int[16];
            for (int c : kids)
                for (int m = 0; m < 16; m++) total[m] += down[c][m];
            for (int c : kids) {
                int bc = bit[c], bp = bit[p];
                out[c][bc | bp]++;
                for (int m = 0; m < 16; m++) {
                    out[c][bc | m] += out[p][m];
                    out[c][bc | bp | m] += total[m] - down[c][m];
                }
            }
        }
        int[] res = new int[n];
        for (int u = 0; u < n; u++) {
            int s = 0;
            for (int m = 0; m < 16; m++) s += (down[u][m] + out[u][m]) * mexOf(m);
            res[u] = s;
        }
        return res;
    }

    private static int bitOf(int x) {
        int[] primes = {2, 3, 5, 7};
        int m = 0;
        for (int i = 0; i < 4; i++) if (x % primes[i] == 0) m |= 1 << i;
        return m;
    }

    private static int mexOf(int mask) {
        int[] primes = {2, 3, 5, 7};
        for (int i = 0; i < 4; i++) if (((mask >> i) & 1) == 0) return primes[i];
        return 11;
    }
}
