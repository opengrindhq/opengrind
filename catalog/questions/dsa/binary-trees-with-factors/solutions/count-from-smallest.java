class Solution {
    public int numFactoredBinaryTrees(int[] arr) {
        final long MOD = 1_000_000_007L;
        int[] values = arr.clone();
        Arrays.sort(values);
        Map<Integer, Long> ways = new HashMap<>();
        long answer = 0;
        for (int x : values) {
            long total = 1;  // the tree that is just x
            for (int a : values) {
                if (a >= x) break;
                int b = x / a;
                int rest = x % a;
                if (rest == 0 && ways.containsKey(b)) {
                    long leftWays = ways.get(a), rightWays = ways.get(b);
                    total = (total + leftWays * rightWays) % MOD;
                }
            }
            ways.put(x, total);
            answer = (answer + total) % MOD;
        }
        return (int) answer;
    }
}
