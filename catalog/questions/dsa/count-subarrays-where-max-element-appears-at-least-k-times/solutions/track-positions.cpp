#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        int top = *max_element(nums.begin(), nums.end());
        vector<int> positions;
        long long total = 0;
        for (int end = 0; end < (int)nums.size(); end++) {
            if (nums[end] == top) positions.push_back(end);
            if ((int)positions.size() >= k) total += positions[positions.size() - k] + 1;
        }
        return total;
    }
};
