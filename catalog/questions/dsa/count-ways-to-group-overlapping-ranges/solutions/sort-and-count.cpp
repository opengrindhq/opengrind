#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countWays(vector<vector<int>>& ranges) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> ordered = ranges;
        sort(ordered.begin(), ordered.end());
        long long ways = 1;
        int reach = -1;  // the largest end seen in the current cluster
        for (const auto& range : ordered) {
            int start = range[0], end = range[1];
            if (start > reach) {
                ways = ways * 2 % MOD;
            }
            reach = max(reach, end);
        }
        return (int)ways;
    }
};
