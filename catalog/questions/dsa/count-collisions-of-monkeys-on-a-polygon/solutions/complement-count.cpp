class Solution {
public:
    int monkeyMove(int n) {
        const long long MOD = 1000000007LL;
        long long result = 1, base = 2, e = n;
        while (e > 0) {
            if (e & 1) result = result * base % MOD;
            base = base * base % MOD;
            e >>= 1;
        }
        return (int)((result - 2 + MOD) % MOD);
    }
};
