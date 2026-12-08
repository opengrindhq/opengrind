#include <algorithm>
#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    double largestSumOfAverages(vector<int>& nums, int k) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        const double neg = -numeric_limits<double>::infinity();
        // best[i]: the best score for the first i elements, with the current number of groups.
        vector<double> best(n + 1, neg);
        for (int i = 1; i <= n; i++) best[i] = (double)prefix[i] / i;
        // Splitting a group never lowers the score, so using exactly k groups gives the best cut.
        for (int groups = 2; groups <= k; groups++) {
            vector<double> next(n + 1, neg);
            for (int i = groups; i <= n; i++) {
                for (int j = groups - 1; j < i; j++) {
                    double value = best[j] + (double)(prefix[i] - prefix[j]) / (i - j);
                    next[i] = max(next[i], value);
                }
            }
            best = next;
        }
        return best[n];
    }
};
