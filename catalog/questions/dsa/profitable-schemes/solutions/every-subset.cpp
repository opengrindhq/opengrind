#include <vector>
using namespace std;

class Solution {
public:
    int profitableSchemes(int n, int minProfit, vector<int>& group, vector<int>& profit) {
        const long long MOD = 1000000007LL;
        int k = (int)group.size();
        long long count = 0;
        // Bit i of mask says whether crime i is in the set.
        for (long long mask = 0; mask < (1LL << k); mask++) {
            vector<int> chosen;
            for (int i = 0; i < k; i++)
                if (mask >> i & 1) chosen.push_back(i);
            int members = 0, earned = 0;
            for (int i : chosen) {
                members += group[i];
                earned += profit[i];
            }
            if (members <= n && earned >= minProfit) count++;
        }
        return (int)(count % MOD);
    }
};
