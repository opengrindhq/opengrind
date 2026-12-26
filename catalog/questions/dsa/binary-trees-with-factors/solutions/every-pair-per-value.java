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
                for (int b : values) {
                    if ((long) a * b == x && ways.containsKey(a) && ways.containsKey(b)) {
                        total = (total + ways.get(a) * ways.get(b)) % MOD;
                    }
                }
            }
            ways.put(x, total);
            answer = (answer + total) % MOD;
        }
        return (int) answer;
    }
}
