#include <vector>
using namespace std;

class Solution {
public:
    int countMultisets(int n, int k) {
        const long long MOD = 1000000007LL;
        // ways[kinds][room]: purchases of at most room items from the first kinds kinds, buying nothing included.
        vector<vector<long long>> ways(n + 1, vector<long long>(k + 1, 1));
        for (int kinds = 1; kinds <= n; kinds++) {
            for (int room = 1; room <= k; room++) {
                long long above = ways[kinds - 1][room];
                long long left = ways[kinds][room - 1];
                long long found = (above + left) % MOD;
                ways[kinds][room] = found;
            }
        }
        long long answer = (ways[n][k] - 1 + MOD) % MOD;
        return (int)answer;
    }
};
