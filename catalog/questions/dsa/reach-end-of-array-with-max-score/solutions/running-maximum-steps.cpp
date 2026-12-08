#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long findMaximumScore(vector<int>& nums) {
        long long total = 0;
        int best = 0;
        for (size_t k = 0; k + 1 < nums.size(); k++) {
            best = max(best, nums[k]);
            total += best;
        }
        return total;
    }
};
