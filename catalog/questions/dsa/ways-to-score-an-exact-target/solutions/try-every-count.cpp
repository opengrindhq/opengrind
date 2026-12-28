#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int waysToReachTarget(int target, vector<vector<int>>& types) {
        const long long MOD = 1000000007LL;
        vector<long long> start(target + 1, 0);  // before any kind: one way to score 0, by solving nothing
        start[0] = 1;
        vector<long long> ways = start;
        for (auto& type : types) {
            int count = type[0], marks = type[1];
            vector<long long> before = ways;  // before[t]: ways to score exactly t with the kinds already handled
            ways.assign(target + 1, 0);       // ways[t]: the same, with this kind as well
            for (int t = 0; t <= target; t++) {
                int fit = t / marks;  // how many questions of this kind fit in t points
                int most = min(count, fit);
                long long skip = before[t];  // solve none of this kind
                long long some = 0;          // solve 1, 2, ... or `most` of this kind
                for (int used = 1; used <= most; used++) {
                    int left = t - used * marks;
                    some += before[left];
                }
                ways[t] = (skip + some) % MOD;
            }
        }
        return (int)ways[target];
    }
};
