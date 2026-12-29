#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestSubarray(vector<int>& nums, int k) {
        int last = (int)nums.size() - k; // the last start with room for k numbers
        vector<int> best(nums.begin(), nums.begin() + k);
        for (int start = 1; start <= last; start++) {
            vector<int> window(nums.begin() + start, nums.begin() + start + k);
            if (window > best) best = window; // vectors compare spot by spot, from the first
        }
        return best;
    }
};
