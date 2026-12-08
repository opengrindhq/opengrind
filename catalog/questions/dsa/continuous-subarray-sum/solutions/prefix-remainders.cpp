#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkSubarraySum(vector<int>& nums, int k) {
        // Remainder -> earliest index where the running total had it; the empty prefix is index -1.
        unordered_map<long long, int> firstSeen;
        firstSeen[0] = -1;
        long long total = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            total = (total + nums[i]) % k;
            auto found = firstSeen.find(total);
            if (found == firstSeen.end()) {
                firstSeen[total] = i;
            } else if (i - found->second >= 2) {
                return true;
            }
        }
        return false;
    }
};
