#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    long long countGood(vector<int>& nums, int k) {
        unordered_map<int, long long> counts;  // how often each value appears in the window nums[left..right]
        long long pairs = 0;                   // equal pairs inside the window
        long long total = 0;
        int left = 0;
        for (int right = 0; right < (int)nums.size(); right++) {
            int value = nums[right];
            long long copies = counts[value];
            pairs += copies;  // the new value pairs with each copy already inside
            counts[value] = copies + 1;
            long long rest = pairs - (counts[nums[left]] - 1);  // the pairs that stay if the leftmost number goes
            while (rest >= k) {
                pairs = rest;
                counts[nums[left]]--;
                left++;
                rest = pairs - (counts[nums[left]] - 1);
            }
            if (pairs >= k) {
                int works = left + 1;  // every start from 0 up to left gives a good subarray
                total += works;
            }
        }
        return total;
    }
};
