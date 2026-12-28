#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int countCompleteSubarrays(vector<int>& nums) {
        int n = nums.size();
        int need = unordered_set<int>(nums.begin(), nums.end()).size();
        int total = 0;
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen;  // the different values in nums[start..end]
            int found = 0;
            for (int end = start; end < n; end++) {
                seen.insert(nums[end]);
                if ((int)seen.size() == need) found++;
            }
            total += found;
        }
        return total;
    }
};
