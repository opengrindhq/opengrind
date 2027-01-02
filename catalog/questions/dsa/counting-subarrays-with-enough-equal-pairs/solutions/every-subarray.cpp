#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countGood(vector<int>& nums, int k) {
        long long total = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            unordered_map<int, long long> counts;  // how often each value appears in nums[left..right]
            long long pairs = 0;                   // equal pairs in nums[left..right]
            int found = 0;
            for (int left = right; left >= 0; left--) {
                long long copies = counts[nums[left]];
                pairs += copies;  // this number pairs with each copy already inside
                counts[nums[left]] = copies + 1;
                if (pairs >= k) found++;
            }
            total += found;
        }
        return total;
    }
};
