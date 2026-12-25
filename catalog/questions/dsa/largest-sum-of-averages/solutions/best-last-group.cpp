#include <algorithm>
#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    double largestSumOfAverages(vector<int>& nums, int k) {
        int n = nums.size();
        // prefix[i]: the sum of the first i elements, so any run's sum is one subtraction.
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        // best[i]: the best score for the first i elements, with the current number of groups.
        const double neg = -numeric_limits<double>::infinity();
        vector<double> best(n + 1, neg);
        for (int i = 1; i <= n; i++) best[i] = (double)prefix[i] / i;
        // Splitting a group never lowers the score, so using exactly k groups gives the best cut.
        for (int groups = 2; groups <= k; groups++) {
            vector<double> fewer = best;  // the same scores with one group fewer
            best.assign(n + 1, neg);
            int earliest = groups - 1;  // every group before the last needs an element
            for (int i = groups; i <= n; i++) {
                for (int j = earliest; j < i; j++) {
                    // The last group is nums[j..i-1].
                    double before = fewer[j];
                    double average = (double)(prefix[i] - prefix[j]) / (i - j);
                    double score = before + average;
                    best[i] = max(best[i], score);
                }
            }
        }
        return best[n];
    }
};
