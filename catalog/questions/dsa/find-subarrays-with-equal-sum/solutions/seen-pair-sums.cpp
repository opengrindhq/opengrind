#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool findSubarrays(vector<int>& nums) {
        unordered_set<long long> seen;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            long long left = nums[i];
            long long right = nums[i + 1];
            long long total = left + right;
            if (seen.count(total)) {
                return true;
            }
            seen.insert(total);
        }
        return false;
    }
};
