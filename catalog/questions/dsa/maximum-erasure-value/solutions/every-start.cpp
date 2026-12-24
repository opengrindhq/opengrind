#include <vector>
#include <unordered_set>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maximumUniqueSubarray(vector<int>& nums) {
        int best = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;
            int total = 0;
            for (int end = start; end < n; end++) {
                if (seen.count(nums[end])) {
                    break;  // every longer run from this start holds both copies too
                }
                seen.insert(nums[end]);
                total += nums[end];
                best = max(best, total);
            }
        }
        return best;
    }
};
