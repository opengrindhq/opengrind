#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& nums) {
        int n = (int)nums.size();
        int best = 0;
        for (int left = 0; left < n; left++) {
            int last = left;  // the farthest position so far that holds the same value
            for (int right = left + 1; right < n; right++) {
                if (nums[right] == nums[left]) {
                    last = right;
                }
            }
            int gap = last - left;
            best = max(best, gap);
        }
        return best;
    }
};
