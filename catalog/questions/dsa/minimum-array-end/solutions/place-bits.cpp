class Solution {
public:
    long long minEnd(int n, int x) {
        long long bits = x;
        long long remaining = (long long) n - 1;
        long long result = bits;
        for (int bit = 0; remaining > 0; bit++) {
            if (((bits >> bit) & 1) == 0) {
                long long digit = remaining & 1;
                if (digit) result |= 1LL << bit;
                remaining >>= 1;
            }
        }
        return result;
    }
};
