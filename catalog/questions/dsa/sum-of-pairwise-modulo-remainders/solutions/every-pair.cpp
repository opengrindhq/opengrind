class Solution {
public:
    int pairwiseModSum(int n) {
        const long long MOD = 1000000007LL;
        long long total = 0;
        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= n; j++) {
                total += i % j + j % i;
            }
        }
        return (int)(total % MOD);
    }
};
