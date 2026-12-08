#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& nums) {
        int total = 0;
        for (int x : nums) total += x;
        // The difference is the total minus twice the right sum, so its parity is the total's parity.
        return total % 2 == 0 ? (int)nums.size() - 1 : 0;
    }
};
