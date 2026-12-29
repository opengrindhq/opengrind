#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumOperations(vector<int>& nums, vector<int>& target) {
        int n = nums.size();
        long long total = 0;
        long long prev = 0;  // before the first entry nothing has to move
        for (int i = 0; i <= n; i++) {
            // How far this entry must move. Past the last entry nothing has to move, so the need is zero again.
            long long need = i < n ? (long long)target[i] - nums[i] : 0;
            long long change = llabs(need - prev);
            total += change;
            prev = need;
        }
        // One move takes at most two off the total, and there is always a move that takes two.
        return total / 2;
    }
};
