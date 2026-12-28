#include <vector>
using namespace std;

class Solution {
public:
    vector<int> coprimePrimeSums(int n) {
        vector<int> phi(n + 1);
        for (int i = 0; i <= n; i++) phi[i] = i;
        vector<int> primes;
        for (int p = 2; p <= n; p++) {
            if (phi[p] == p) {
                primes.push_back(p);
                for (int m = p; m <= n; m += p) {
                    int share = phi[m] / p;
                    phi[m] -= share;
                }
            }
        }
        vector<int> s(n + 1, 0);
        for (int q : primes) {
            for (int m = q; m <= n; m += q) {
                int x = m / q;
                int c = phi[x] + 1;
                s[m] += c;
            }
        }
        return vector<int>(s.begin() + 1, s.end());
    }
};
