class Solution {
public:
    int integerBreak(int n) {
        // A split into two pieces of size 1 or 2 is only worth it for the smallest numbers.
        if (n == 2) return 1;
        if (n == 3) return 2;
        int product = 1;
        // Take threes off until 4 or less is left. A 4 kept whole is as good as two 2s.
        while (n > 4) {
            product *= 3;
            n -= 3;
        }
        return product * n;
    }
};
