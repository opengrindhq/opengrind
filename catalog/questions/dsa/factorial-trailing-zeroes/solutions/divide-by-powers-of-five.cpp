class Solution {
public:
    int trailingZeroes(int n) {
        int total = 0;
        long long power = 5;
        while (power <= n) {
            int count = (int)(n / power);  // how many numbers up to n are multiples of power
            total += count;
            power *= 5;
        }
        return total;
    }
};
