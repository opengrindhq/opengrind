#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& arr, int k) {
        int n = arr.size();
        vector<int> dp(n, 0);
        for (int j = 1; j < n; j++) {
            int first = max(0, j - k);
            vector<int> totals;
            for (int i = first; i < j; i++) totals.push_back(dp[i] + abs(arr[j] - arr[i]));
            dp[j] = *min_element(totals.begin(), totals.end());
        }
        return dp[n - 1];
    }
};
