#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialPrimes(int n) {
        if (n < 2) return 0;

        // Strike out every number that a smaller prime divides.
        vector<char> prime(n + 1, 1);
        prime[0] = prime[1] = 0;
        for (long long i = 2; i * i <= n; i++) {
            if (prime[i]) {
                long long start = i * i;
                for (long long j = start; j <= n; j += i) prime[j] = 0;
            }
        }

        // Mark every sum of a square and a fourth power that fits.
        vector<char> marked(n + 1, 0);
        for (long long a = 1; a * a + 1 <= n; a++) {
            long long square = a * a;
            for (long long b = 1;; b++) {
                long long fourth = b * b * b * b;
                long long v = square + fourth;
                if (v > n) break;
                marked[v] = 1;
            }
        }

        // Count the numbers that are in both lists.
        int count = 0;
        for (int p = 2; p <= n; p++) {
            if (prime[p] && marked[p]) count++;
        }
        return count;
    }
};
