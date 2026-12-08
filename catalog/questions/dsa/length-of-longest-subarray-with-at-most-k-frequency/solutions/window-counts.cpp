#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubarrayLength(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        int left = 0, best = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            counts[nums[right]]++;
            // Only the value just added can be over k, so shrink until it is back to k.
            while (counts[nums[right]] > k) {
                counts[nums[left]]--;
                left++;
            }
            best = max(best, right - left + 1);
        }
        return best;
    }
};
