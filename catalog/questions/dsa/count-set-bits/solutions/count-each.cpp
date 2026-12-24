class Solution {
public:
    int countSetBits(int n) {
        long long total = 0;
        for (int i = 1; i <= n; i++) {
            int ones = __builtin_popcount(i);
            total += ones;
        }
        return (int)(total % 1000000007LL);
    }
};
