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
                for (int m = p; m <= n; m += p) phi[m] -= phi[m] / p;
            }
        }
        vector<int> g(n + 1, 0);
        for (int p : primes) {
            for (int m = p; m <= n; m += p) g[m] += phi[m / p] + 1;
        }
        return vector<int>(g.begin() + 1, g.end());
    }
};
