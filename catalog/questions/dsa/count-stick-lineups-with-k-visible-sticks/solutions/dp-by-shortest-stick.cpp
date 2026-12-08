#include <vector>
using namespace std;

class Solution {
public:
    int countLineups(int n, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(1, 1);
        for (int size = 1; size <= n; size++) {
            vector<long long> next(size + 1, 0);
            for (int seen = 1; seen <= size; seen++) {
                long long behind = seen < (int)ways.size() ? ways[seen] * (size - 1) : 0;
                next[seen] = (ways[seen - 1] + behind) % MOD;
            }
            ways = next;
        }
        return (int)ways[k];
    }
};
