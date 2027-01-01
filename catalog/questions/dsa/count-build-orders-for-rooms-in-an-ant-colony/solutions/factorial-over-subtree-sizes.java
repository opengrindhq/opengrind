class Solution {
    public int waysToBuildRooms(int[] prevRoom) {
        final long MOD = 1000000007L;
        int n = prevRoom.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int room = 1; room < n; room++) children.get(prevRoom[room]).add(room);
        int[] order = new int[n];
        int filled = 1;
        for (int k = 0; k < filled; k++) {
            for (int child : children.get(order[k])) order[filled++] = child;
        }
        long[] size = new long[n];
        Arrays.fill(size, 1);
        for (int k = n - 1; k >= 1; k--) {
            int room = order[k];
            int above = prevRoom[room];
            size[above] += size[room];
        }
        long product = 1;
        for (int i = 0; i < n; i++) product = product * size[i] % MOD;
        long ways = 1;
        for (int count = 2; count <= n; count++) ways = ways * count % MOD;
        return (int) (ways * power(product, MOD - 2, MOD) % MOD);
    }

    private static long power(long base, long exp, long mod) {
        long result = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % mod;
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
