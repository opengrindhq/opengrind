#include <vector>
using namespace std;

class Solution {
public:
    int countWays(vector<int>& nums) {
        int n = nums.size();
        int ways = 0;
        for (int k = 0; k <= n; k++) {
            int below = 0;  // students who must be picked
            int equal = 0;  // students who can't be happy at this size
            for (int x : nums) {
                if (x < k) below++;
                if (x == k) equal++;
            }
            if (equal == 0 && below == k) {
                ways++;
            }
        }
        return ways;
    }
};
