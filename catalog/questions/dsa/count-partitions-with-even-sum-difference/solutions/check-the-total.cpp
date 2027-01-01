#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& nums) {
        int total = 0;
        for (int num : nums) total += num;
        // The difference is the total minus the right sum twice, so it is even exactly when the total is.
        return total % 2 == 0 ? (int)nums.size() - 1 : 0;
    }
};
