#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(int n, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> start(k + 1, 0);
        start[0] = 1;  // no chocolates: one way with no bags
        vector<long long> prev = start;
        for (int i = 1; i <= n; i++) {
            vector<long long> cur(k + 1, 0);
            for (int j = 1; j <= min(i, k); j++) {
                long long joined = j * prev[j]; // chocolate i joins one of the j bags
                long long alone = prev[j - 1]; // chocolate i gets its own bag
                long long ways = (joined + alone) % MOD;
                cur[j] = ways;
            }
            prev = cur;
        }
        return (int)prev[k];
    }
};
