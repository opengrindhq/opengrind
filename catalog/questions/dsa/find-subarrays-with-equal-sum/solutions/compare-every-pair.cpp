#include <vector>
using namespace std;

class Solution {
public:
    bool findSubarrays(vector<int>& nums) {
        vector<long long> sums;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            sums.push_back((long long)nums[i] + nums[i + 1]);
        }
        for (size_t i = 0; i < sums.size(); i++) {
            for (size_t j = i + 1; j < sums.size(); j++) {
                if (sums[i] == sums[j]) {
                    return true;
                }
            }
        }
        return false;
    }
};
