#include <vector>
using namespace std;

class Solution {
public:
    int waysToReachTarget(int target, vector<vector<int>>& types) {
        const long long MOD = 1000000007LL;
        vector<long long> ways(target + 1, 0);  // ways[t]: ways to score exactly t using the kinds so far
        ways[0] = 1;
        for (auto& type : types) {
            int count = type[0], marks = type[1];
            vector<long long> next(target + 1, 0);
            for (int t = 0; t <= target; t++) {
                long long v = ways[t];
                if (t >= marks) v += next[t - marks];
                // Drop the old ways that would need more than `count` questions of this kind.
                if (t >= (count + 1) * marks) v -= ways[t - (count + 1) * marks];
                next[t] = ((v % MOD) + MOD) % MOD;
            }
            ways = next;
        }
        return (int)ways[target];
    }
};
