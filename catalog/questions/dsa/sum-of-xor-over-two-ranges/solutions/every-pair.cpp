class Solution {
public:
    int xorSum(int a, int b, int c, int d) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int i = a; i <= b; i++) {
            for (int j = c; j <= d; j++) {
                int value = i ^ j;
                total += value;
            }
        }
        return (int)(total % MOD);
    }
};
