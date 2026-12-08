#include <vector>
using namespace std;

class Solution {
public:
    int subarraysWithKDistinct(vector<int>& nums, int k) {
        return atMost(nums, k) - atMost(nums, k - 1);
    }

private:
    int atMost(const vector<int>& nums, int limit) {
        if (limit == 0) return 0;
        vector<int> counts(nums.size() + 1, 0);
        int distinct = 0, left = 0;
        long long total = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            if (counts[nums[right]]++ == 0) distinct++;
            while (distinct > limit) {
                if (--counts[nums[left]] == 0) distinct--;
                left++;
            }
            total += right - left + 1;
        }
        return (int)total;
    }
};
