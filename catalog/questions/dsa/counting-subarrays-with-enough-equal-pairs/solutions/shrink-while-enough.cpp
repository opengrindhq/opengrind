#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countGood(vector<int>& nums, int k) {
        unordered_map<int, long long> counts;
        long long pairs = 0, total = 0;
        int left = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            pairs += counts[nums[right]];
            counts[nums[right]]++;
            while (pairs - (counts[nums[left]] - 1) >= k) {
                pairs -= counts[nums[left]] - 1;
                counts[nums[left]]--;
                left++;
            }
            if (pairs >= k) total += left + 1;
        }
        return total;
    }
};
