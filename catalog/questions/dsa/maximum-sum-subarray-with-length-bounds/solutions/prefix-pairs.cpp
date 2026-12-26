#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumWithLengthBounds(vector<int>& profit, int low, int high) {
        int n = profit.size();
        vector<int> prefix(n + 1, 0);  // prefix[k]: the total of the first k days
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
        int best = INT_MIN;
        for (int j = low; j <= n; j++) {
            int oldest = max(0, j - high);
            for (int i = oldest; i <= j - low; i++) {
                int total = prefix[j] - prefix[i];
                best = max(best, total);
            }
        }
        return best;
    }
};
