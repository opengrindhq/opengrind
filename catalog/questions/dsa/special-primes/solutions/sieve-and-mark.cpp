#include <vector>
using namespace std;

class Solution {
public:
    int countSpecialPrimes(int n) {
        if (n < 2) return 0;
        vector<char> prime(n + 1, 1);
        prime[0] = prime[1] = 0;
        for (long long i = 2; i * i <= n; i++) {
            if (prime[i]) {
                for (long long j = i * i; j <= n; j += i) prime[j] = 0;
            }
        }
        vector<char> rep(n + 1, 0);
        for (long long a = 1; a * a + 1 <= n; a++) {
            for (long long b = 1;; b++) {
                long long v = a * a + b * b * b * b;
                if (v > n) break;
                rep[v] = 1;
            }
        }
        int count = 0;
        for (int p = 2; p <= n; p++) {
            if (prime[p] && rep[p]) count++;
        }
        return count;
    }
};
