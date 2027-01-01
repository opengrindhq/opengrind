class Solution {
public:
    int countSmoothMultiples(int n, int d) {
        int primes[3] = {2, 3, 5};
        int total = 0;
        for (long long multiple = d; multiple <= n; multiple += d) {
            long long rest = multiple;
            for (int p : primes) {
                while (rest % p == 0) rest /= p;
            }
            if (rest == 1) total++;
        }
        return total;
    }
};
