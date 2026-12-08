#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& nums, int limit) {
        int n = (int)nums.size(), pairs = n / 2;
        // gain[t]: change in how many pairs can reach total t with one move; exact[t]: pairs already at t.
        vector<int> gain(2 * limit + 2, 0), exact(2 * limit + 2, 0);
        for (int i = 0; i < pairs; i++) {
            int a = nums[i], b = nums[n - 1 - i];
            gain[min(a, b) + 1]++;
            gain[max(a, b) + limit + 1]--;
            exact[a + b]++;
        }
        int best = 2 * pairs, reachable = 0;
        for (int total = 2; total <= 2 * limit; total++) {
            reachable += gain[total];
            best = min(best, 2 * pairs - reachable - exact[total]);
        }
        return best;
    }
};
