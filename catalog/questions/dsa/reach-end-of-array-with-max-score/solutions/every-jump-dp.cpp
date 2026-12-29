#include <vector>
using namespace std;

class Solution {
public:
    long long findMaximumScore(vector<int>& nums) {
        int n = nums.size();
        vector<long long> best(n, 0);  // best[j]: the largest score for reaching index j
        for (int j = 1; j < n; j++) {
            vector<long long> totals(j);  // totals[i]: the score when the last jump goes from i to j
            int start = 0;  // the start with the largest total
            for (int i = 0; i < j; i++) {
                totals[i] = best[i] + (long long)(j - i) * nums[i];
                if (totals[i] > totals[start]) start = i;
            }
            best[j] = totals[start];
        }
        return best[n - 1];
    }
};
