#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCapability(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int best = -1;
        for (long long mask = 1; mask < (1LL << n); mask++) {
            // Bit i of mask says whether house i is robbed.
            vector<int> picked;
            bool touching = false;
            int capability = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    if (!picked.empty() && picked.back() == i - 1) {
                        touching = true;
                    }
                    picked.push_back(i);
                    capability = max(capability, nums[i]);
                }
            }
            if ((int)picked.size() < k || touching) {
                continue;
            }
            if (best == -1 || capability < best) {
                best = capability;
            }
        }
        return best;
    }
};
