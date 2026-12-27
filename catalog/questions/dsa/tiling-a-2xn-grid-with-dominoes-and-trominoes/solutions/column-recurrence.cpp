#include <vector>
using namespace std;

class Solution {
public:
    int countTilings(int n) {
        const long long MOD = 1000000007LL;
        // f[w] is how many tilings a strip w columns wide has. An empty strip has one: no pieces.
        vector<long long> f = {1};
        for (int width = 1; width <= n; width++) {
            // Sort the tilings by how they start. A start wider than the strip adds none.
            long long domino = f[width - 1];
            long long square = width >= 2 ? f[width - 2] : 0;
            long long lPair = width >= 3 ? 2 * f[width - 3] : 0;  // two locked L-trominoes, either way up
            long long total = (domino + square + lPair) % MOD;
            f.push_back(total);
        }
        return (int)f[n];
    }
};
