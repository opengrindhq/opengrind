#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool findSubarrays(vector<int>& nums) {
        unordered_set<long long> seen;
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            long long total = (long long)nums[i] + nums[i + 1];
            if (seen.count(total)) {
                return true;
            }
            seen.insert(total);
        }
        return false;
    }
};
