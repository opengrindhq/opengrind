class Solution {
public:
    int nonSpecialCount(int l, int r) {
        int special = 0;
        for (int x = l; x <= r; x++) {
            // Count all divisors of x, pairing each small divisor d with its partner x / d.
            int divisors = 0;
            for (int d = 1; d * d <= x; d++) {
                if (x % d == 0) {
                    int partner = x / d;
                    divisors += d == partner ? 1 : 2;
                }
            }
            // Proper divisors leave out x itself, so x is special when it has exactly three divisors in all.
            if (divisors == 3) {
                special++;
            }
        }
        return (r - l + 1) - special;
    }
};
