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
            long added = power - 1;
            total = (total + added) % MOD;
        }
        return (int) total;
    }
}
