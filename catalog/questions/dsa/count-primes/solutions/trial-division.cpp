class Solution {
public:
    int countPrimes(int n) {
        int count = 0;
        for (int k = 2; k < n; k++) {
            int divisor = 0;
            for (int d = 2; d * d <= k; d++) {
                if (k % d == 0) {
                    divisor = d;
                    break;
                }
            }
            if (divisor == 0) count++;
        }
        return count;
    }
};
