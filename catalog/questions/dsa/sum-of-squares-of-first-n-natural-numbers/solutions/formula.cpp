class Solution {
public:
    long long sumOfSquares(int n) {
        long long m = n;
        return m * (m + 1) * (2 * m + 1) / 6;
    }
};
