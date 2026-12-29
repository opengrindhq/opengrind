#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int getMinDistance(vector<int>& nums, int target, int start) {
        int best = INT_MAX;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == target) {
                int distance = abs(i - start);
                best = min(best, distance);
            }
        }
        return best;
    }
};
