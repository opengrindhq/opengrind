#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minAlternatingDiff(vector<int>& nums) {
        int diff = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            diff += (i % 2 == 1) ? nums[i] : -nums[i];
        }
        return min(diff, -diff);
    }
};
