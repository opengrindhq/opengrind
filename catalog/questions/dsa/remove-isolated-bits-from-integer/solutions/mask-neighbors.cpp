class Solution {
public:
    int removeIsolatedBits(int n) {
        if (n == 0) return 0;
        int isolated = n & ~(n << 1) & ~(n >> 1);
        isolated &= ~1;
        isolated &= ~(1 << (31 - __builtin_clz(n)));
        return n & ~isolated;
    }
};
