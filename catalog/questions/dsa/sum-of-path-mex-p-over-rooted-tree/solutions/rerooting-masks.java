class Solution {
    private static final int[] PRIMES = {2, 3, 5, 7};

    public int[] sumPathMexP(int[] parent, int[] values) {
        int n = values.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = 0;
        for (int node = 0; node < n; node++) {
            if (parent[node] < 0) root = node;
            else children.get(parent[node]).add(node);
        }
        int[] cover = new int[n];
        for (int i = 0; i < n; i++) cover[i] = covered(values[i]);
        int[] order = new int[n];
        int tail = 0;
        order[tail++] = root;
        for (int head = 0; head < tail; head++)
            for (int child : children.get(order[head])) order[tail++] = child;

        // down[u][s]: nodes v in u's subtree whose path from u covers exactly the primes in set s
        int[][] down = new int[n][16];
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            down[u][cover[u]] += 1;
            for (int child : children.get(u))
                for (int s = 0; s < 16; s++)
                    down[u][s | cover[u]] += down[child][s];
        }

        // out[c][s]: nodes v outside c's subtree whose path from c covers exactly set s
        int[][] out = new int[n][16];
        for (int p : order) {
            int[] below = new int[16];
            for (int child : children.get(p))
                for (int s = 0; s < 16; s++) below[s] += down[child][s];
            for (int c : children.get(p)) {
                // rest[s]: the same count from p, for every node outside c's subtree
                int[] rest = out[p].clone();
                rest[cover[p]] += 1;
                for (int s = 0; s < 16; s++) rest[s | cover[p]] += below[s] - down[c][s];
                for (int s = 0; s < 16; s++) out[c][s | cover[c]] += rest[s];
            }
        }

        int[] answer = new int[n];
        for (int node = 0; node < n; node++) {
            int total = 0;
            for (int s = 0; s < 16; s++) total += (down[node][s] + out[node][s]) * smallestMissing(s);
            answer[node] = total;
        }
        return answer;
    }

    private static int covered(int value) {
        // Bit i is set when PRIMES[i] divides the value.
        int s = 0;
        for (int i = 0; i < 4; i++) if (value % PRIMES[i] == 0) s |= 1 << i;
        return s;
    }

    private static int smallestMissing(int s) {
        for (int i = 0; i < 4; i++) if (((s >> i) & 1) == 0) return PRIMES[i];
        return 11;
    }
}
