class Solution {
    private static final long MOD = 1_000_000_007L;

    public int numberOfWays(String s, String t, long k) {
        int n = s.length();
        String doubled = s + s;
        if (!doubled.contains(t)) {
            return 0;
        }
        long period = doubled.indexOf(s, 1);
        long copies = n / period;
        long same = s.equals(t) ? 1 : 0;
        long sign = (k % 2 == 1) ? -1 : 1;
        long power = modPow(n - 1, k, MOD);
        long inverse = modPow(n, MOD - 2, MOD);
        long allOther = Math.floorMod(power - sign, MOD);
        long other = allOther * inverse % MOD;
        long allBack = Math.floorMod(power + (n - 1) * sign, MOD);
        long back = allBack * inverse % MOD;
        long answer = (same * back + (copies - same) * other) % MOD;
        return (int) answer;
    }

    private static long modPow(long base, long exp, long mod) {
        long result = 1;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
