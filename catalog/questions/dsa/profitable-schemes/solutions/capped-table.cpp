#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int profitableSchemes(int n, int minProfit, vector<int>& group, vector<int>& profit) {
        const long long MOD = 1000000007LL;
        vector<vector<long long>> ways(n + 1, vector<long long>(minProfit + 1, 0));
        for (int j = 0; j <= n; j++) ways[j][0] = 1;
        for (size_t i = 0; i < group.size(); i++) {
            int g = group[i], p = profit[i];
            for (int j = n; j >= g; j--)
                for (int k = minProfit; k >= 0; k--)
                    ways[j][k] = (ways[j][k] + ways[j - g][max(0, k - p)]) % MOD;
        }
        return (int)ways[n][minProfit];
    }
};
