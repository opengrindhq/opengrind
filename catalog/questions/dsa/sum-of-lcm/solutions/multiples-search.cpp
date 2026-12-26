class Solution {
public:
    long long sumOfLcm(int n) {
        long long total = 0;
        for (int i = 1; i <= n; i++) {
            // Try n, 2n, 3n and so on until i divides one of them.
            long long k = 1;
            while ((k * n) % i != 0) k++;
            long long multiple = k * n;
            total += multiple;
        }
        return total;
    }
};
