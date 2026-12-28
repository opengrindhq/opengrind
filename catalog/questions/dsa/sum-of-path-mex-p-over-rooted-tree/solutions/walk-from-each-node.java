class Solution {
    private static final int[] PRIMES = {2, 3, 5, 7};

    public int[] sumPathMexP(int[] parent, int[] values) {
        int n = values.length;
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) neighbours.add(new ArrayList<>());
        for (int node = 0; node < n; node++) {
            int par = parent[node];
            if (par >= 0) {
                neighbours.get(node).add(par);
                neighbours.get(par).add(node);
            }
        }
        int[] cover = new int[n];
        for (int i = 0; i < n; i++) cover[i] = covered(values[i]);
        int[] answer = new int[n];
        for (int start = 0; start < n; start++) {
            int[] missing = new int[n];
            Deque<int[]> stack = new ArrayDeque<>();
            stack.push(new int[] {start, -1, cover[start]});
            while (!stack.isEmpty()) {
                int[] top = stack.pop();
                int node = top[0], previous = top[1], s = top[2];
                missing[node] = smallestMissing(s);
                for (int next : neighbours.get(node))
                    if (next != previous) stack.push(new int[] {next, node, s | cover[next]});
            }
            int total = 0;
            for (int prime : missing) total += prime;
            answer[start] = total;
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
