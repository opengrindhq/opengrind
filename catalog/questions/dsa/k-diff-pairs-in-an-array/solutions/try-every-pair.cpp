#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int findPairs(vector<int>& nums, int k) {
        set<pair<int, int>> pairs;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            for (size_t j = i + 1; j < nums.size(); j++) {
                int low = min(nums[i], nums[j]);
                int high = max(nums[i], nums[j]);
                int gap = high - low;
                if (gap == k) {
                    // Smaller value first, so a repeat is the same entry and the set drops it.
                    pairs.insert({low, high});
                }
            }
        }
        return (int)pairs.size();
    }
};
