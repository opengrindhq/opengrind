#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countWays(vector<vector<int>>& ranges) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> sorted = ranges;
        sort(sorted.begin(), sorted.end());
        long long ways = 1, reach = -1;
        for (const auto& range : sorted) {
            if (range[0] > reach) {
                ways = ways * 2 % MOD;
            }
            reach = max(reach, (long long)range[1]);
        }
        return (int)ways;
    }
};
