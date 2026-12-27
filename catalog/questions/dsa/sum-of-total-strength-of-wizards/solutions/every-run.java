class Solution {
    public int totalStrength(int[] strength) {
        final long MOD = 1_000_000_007L;
        long total = 0;
        int n = strength.length;
        for (int start = 0; start < n; start++) {
            long weakest = strength[start];
            long runSum = 0;
            for (int end = start; end < n; end++) {
                runSum = (runSum + strength[end]) % MOD;
                weakest = Math.min(weakest, strength[end]);
                long score = weakest * runSum % MOD;
                total = (total + score) % MOD;
            }
        }
        return (int) total;
    }
}
