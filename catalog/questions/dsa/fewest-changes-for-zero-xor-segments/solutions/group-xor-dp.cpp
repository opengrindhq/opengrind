#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minChanges(vector<int>& nums, int k) {
        const int V = 1024;
        const int INF = 1000000000;
        int n = nums.size();
        vector<int> dp(V, INF);
        dp[0] = 0;
        for (int j = 0; j < k; j++) {
            vector<int> cnt(V, 0);
            vector<int> present;
            int size = 0;
            for (int i = j; i < n; i += k) {
                size++;
                if (cnt[nums[i]]++ == 0) present.push_back(nums[i]);
            }
            int cheapest = *min_element(dp.begin(), dp.end());
            // A value no position in the group holds costs size; the cheapest state covers every value not present.
            vector<int> fresh(V, cheapest + size);
            for (int v : present) {
                int cost = size - cnt[v];
                for (int x = 0; x < V; x++) fresh[x] = min(fresh[x], dp[x ^ v] + cost);
            }
            dp = fresh;
        }
        return dp[0];
    }
};
