#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestSubarray(vector<int>& nums, int k) {
        int last = (int)nums.size() - k; // the last start with room for k numbers
        int best = 0;
        for (int start = 1; start <= last; start++) {
            // No value repeats, so the first numbers of two windows always differ.
            if (nums[start] > nums[best]) best = start;
        }
        return vector<int>(nums.begin() + best, nums.begin() + best + k);
    }
};
