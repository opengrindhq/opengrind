class Solution {
public:
    long long minEnd(int n, int x) {
        long long value = x;
        for (int i = 0; i < n - 1; i++) {
            value++;
            long long kept = value & x;
            while (kept != x) {
                value++;
                kept = value & x;
            }
        }
        return value;
    }
};
