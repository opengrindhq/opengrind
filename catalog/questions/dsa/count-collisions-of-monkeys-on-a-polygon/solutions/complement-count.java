class Solution {
    public int monkeyMove(int n) {
        final long MOD = 1000000007L;
        long result = 1, base = 2;
        int e = n;
        while (e > 0) {
            if ((e & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            e >>= 1;
        }
        return (int) ((result - 2 + MOD) % MOD);
    }
}
