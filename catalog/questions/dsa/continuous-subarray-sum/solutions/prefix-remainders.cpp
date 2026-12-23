#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkSubarraySum(vector<int>& nums, int k) {
        // Remainder -> first index where the running total left it; -1 is before the list.
        unordered_map<long long, int> firstSeen;
        firstSeen[0] = -1;
        long long total = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            total += nums[i];
            long long remainder = total % k;
            if (!firstSeen.count(remainder)) firstSeen[remainder] = i;
            int first = firstSeen[remainder];
            int length = i - first;  // how many numbers were added since then; 0 when the remainder is new
            if (length >= 2) return true;
        }
        return false;
    }
};
