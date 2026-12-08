class Solution {
public:
    int trailingZeroes(int n) {
        int total = 0;
        for (long long power = 5; power <= n; power *= 5) {
            total += (int)(n / power);
        }
        return total;
    }
};
