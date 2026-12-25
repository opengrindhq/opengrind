#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int profitableSchemes(int n, int minProfit, vector<int>& group, vector<int>& profit) {
        const long long MOD = 1000000007LL;
        // ways[j][k]: sets of the crimes so far that need at most j members and earn at least k.
        // Before any crime there is only the empty set, which earns 0.
        vector<vector<long long>> ways(n + 1, vector<long long>(minProfit + 1, 0));
        for (int j = 0; j <= n; j++) ways[j][0] = 1;
        for (size_t i = 0; i < group.size(); i++) {
            int g = group[i], p = profit[i];
            // Going down in j: row j - g has not been changed for this crime yet, so no set takes it twice.
            for (int j = n; j >= g; j--) {
                int left = j - g;
                vector<long long> leave = ways[j], take(minProfit + 1);
                // Once this crime is taken, the rest must earn k - p. Below 0 there is nothing more to earn.
                for (int k = 0; k <= minProfit; k++) take[k] = ways[left][max(0, k - p)];
                for (int k = 0; k <= minProfit; k++) ways[j][k] = (leave[k] + take[k]) % MOD;
            }
        }
        return (int)ways[n][minProfit];
    }
};
