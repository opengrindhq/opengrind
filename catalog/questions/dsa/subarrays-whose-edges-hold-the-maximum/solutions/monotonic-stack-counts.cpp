#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfSubarrays(vector<int>& nums) {
        long long total = 0;
        // Entries are (value, copies). Values fall from bottom to top.
        vector<pair<int, long long>> stack;
        for (int x : nums) {
            while (!stack.empty() && stack.back().first < x) {
                stack.pop_back();  // x blocks every copy of this value for good
            }
            long long pairs = 0;
            if (!stack.empty() && stack.back().first == x) {
                pairs = stack.back().second;
                stack.back().second++;
            } else {
                stack.push_back({x, 1});
            }
            long long added = pairs + 1;  // one subarray for each earlier copy, and the element alone
            total += added;
        }
        return total;
    }
};
