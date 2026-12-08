class Solution {
public:
    int bitwiseComplement(int n) {
        // Zero has no bits to flip; its binary form is a single 0, so the complement is 1.
        if (n == 0) return 1;
        int next = 1;
        while (next <= n) next <<= 1;  // the smallest power of two above n
        return (next - 1) ^ n;
    }
};
