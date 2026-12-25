#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int k) {
        int top = *max_element(nums.begin(), nums.end());
        int n = (int)nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int copies = 0;
            int found = 0;
            for (int end = start; end < n; end++) {
                if (nums[end] == top) copies++;
                if (copies >= k) found++;
            }
            total += found;
        }
        return total;
    }
};
