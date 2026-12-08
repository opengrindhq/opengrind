#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k, int numOperations) {
        int top = *max_element(nums.begin(), nums.end());
        int lowest = *min_element(nums.begin(), nums.end());
        vector<int> count(top + 1, 0);
        for (int v : nums) count[v]++;
        // atMost[v] is how many elements are at most v.
        vector<int> atMost(top + 1, 0);
        int running = 0;
        for (int v = 0; v <= top; v++) {
            running += count[v];
            atMost[v] = running;
        }
        int best = 0;
        for (int target = lowest - k; target <= top + k; target++) {
            int high = min(target + k, top);
            if (high < 0) continue;
            int below = target - k - 1;
            int window = atMost[high] - (below >= 0 ? atMost[below] : 0);
            int equal = (target >= 0 && target <= top) ? count[target] : 0;
            best = max(best, min(equal + numOperations, window));
        }
        return best;
    }
};
