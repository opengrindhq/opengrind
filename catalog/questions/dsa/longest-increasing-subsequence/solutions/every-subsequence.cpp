#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lengthOfLis(vector<int>& nums) {
        int n = (int)nums.size();
        int best = 0;
        // Each bit of mask says whether that value is kept.
        for (long long mask = 1; mask < (1LL << n); mask++) {
            vector<int> picked;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    picked.push_back(nums[i]);
                }
            }
            bool rising = true;
            for (size_t k = 1; k < picked.size(); k++) {
                if (picked[k - 1] >= picked[k]) {
                    rising = false;
                    break;
                }
            }
            if (rising) {
                best = max(best, (int)picked.size());
            }
        }
        return best;
    }
};
