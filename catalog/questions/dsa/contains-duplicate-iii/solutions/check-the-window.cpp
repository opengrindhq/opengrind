#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsNearbyAlmostDuplicate(vector<int>& nums, int indexDiff, int valueDiff) {
        for (int i = 0; i < (int)nums.size(); i++) {
            for (int j = max(0, i - indexDiff); j < i; j++) {
                long long gap = llabs((long long)nums[i] - nums[j]);
                if (gap <= valueDiff) return true;
            }
        }
        return false;
    }
};
