class Solution {
    public int countVowelPermutation(int n) {
        final long MOD = 1000000007L;
        long a = 1, e = 1, i = 1, o = 1, u = 1;
        for (int length = 2; length <= n; length++) {
            long na = (e + i + u) % MOD;
            long ne = (a + i) % MOD;
            long ni = (e + o) % MOD;
            long no = i;
            long nu = (i + o) % MOD;
            a = na; e = ne; i = ni; o = no; u = nu;
        }
        long total = (a + e + i + o + u) % MOD;
        return (int) total;
    }
}
