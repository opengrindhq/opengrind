class Solution {
public:
    int integerBreak(int n) {
        // 2 and 3 are worth more whole than cut, but n must be cut once.
        if (n == 2) return 1;
        if (n == 3) return 2;
        int product = 1;
        int left = n;
        int total = left;  // the product if the cutting stops here
        // Cut threes off until 4 or less is left. A 4 kept whole is as good as two 2s.
        while (left > 4) {
            product *= 3;
            left -= 3;
            total = product * left;
        }
        return total;
    }
};
