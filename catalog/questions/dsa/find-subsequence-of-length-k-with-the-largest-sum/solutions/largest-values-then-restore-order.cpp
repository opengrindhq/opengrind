#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> maxSubsequence(vector<int>& nums, int k) {
        vector<int> order(nums.size());
        for (int i = 0; i < (int)nums.size(); i++) {
            order[i] = i;
        }
        sort(order.begin(), order.end(), [&](int a, int b) { return nums[a] > nums[b]; });
        vector<int> keep(order.begin(), order.begin() + k);
        sort(keep.begin(), keep.end());
        vector<int> result;
        for (int i : keep) {
            result.push_back(nums[i]);
        }
        return result;
    }
};
