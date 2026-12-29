class Solution {
    // COPRIME[x] lists the values from 1 to 50 that are coprime with x.
    private static final int[][] COPRIME = new int[51][];
    static {
        for (int x = 1; x <= 50; x++) {
            int count = 0;
            for (int y = 1; y <= 50; y++) if (gcd(x, y) == 1) count++;
            COPRIME[x] = new int[count];
            count = 0;
            for (int y = 1; y <= 50; y++) if (gcd(x, y) == 1) COPRIME[x][count++] = y;
        }
    }

    public int[] getCoprimes(int[] nums, int[][] edges) {
        int n = nums.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        int[] answer = new int[n];
        Arrays.fill(answer, -1);
        int[] parent = new int[n], depth = new int[n], saved = new int[n];
        Arrays.fill(parent, -1);
        // deepest[value] is the deepest node on the current path that holds that value.
        int[] deepest = new int[51];
        Arrays.fill(deepest, -1);
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int v = stack.pop();
            if (v < 0) {
                int node = ~v;
                deepest[nums[node]] = saved[node];
                continue;
            }
            int x = nums[v];
            int[] coprime = COPRIME[x];
            List<Integer> near = new ArrayList<>();
            for (int y : coprime) if (deepest[y] != -1) near.add(deepest[y]);
            int best = -1;
            for (int u : near) if (best == -1 || depth[u] > depth[best]) best = u;
            answer[v] = best;
            saved[v] = deepest[x];
            deepest[x] = v;
            stack.push(~v);
            for (int w : adj.get(v)) {
                if (w != parent[v]) {
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    stack.push(w);
                }
            }
        }
        return answer;
    }

    private static int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
