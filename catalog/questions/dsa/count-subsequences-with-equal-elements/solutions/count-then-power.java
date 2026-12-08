class Solution {
    public int countEqualSubsequences(int[] arr) {
        final long MOD = 1000000007L;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : arr) {
            counts.put(x, counts.getOrDefault(x, 0) + 1);
        }
        long total = 0;
        for (int c : counts.values()) {
            long power = 1;
            for (int i = 0; i < c; i++) {
                power = power * 2 % MOD;
            }
            total = (total + power - 1 + MOD) % MOD;
        }
        return (int) total;
    }
}
