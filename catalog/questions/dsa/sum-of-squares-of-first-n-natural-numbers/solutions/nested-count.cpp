class Solution {
public:
    long long sumOfSquares(int n) {
        long long total = 0;
        for (int i = 1; i <= n; i++) {
            for (int count = 0; count < i; count++) {
                total += i;
            }
        }
        return total;
    }
};
