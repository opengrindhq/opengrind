#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int adds = 0, longest = 0;
        for (int x : nums) {
            int ones = 0, digits = 0;
            for (int rest = x; rest > 0; rest >>= 1) {
                ones += rest & 1;
                digits++;
            }
            adds += ones;
            longest = max(longest, digits);
        }
        // Doubling acts on the whole array, so only the longest number sets how many doublings are needed.
        int doublings = max(longest - 1, 0);
        return adds + doublings;
    }
};
