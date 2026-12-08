#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minChanges(vector<int>& nums, int k) {
        int n = nums.size();
        int pairs = n / 2;
        vector<int> reachCount(k + 1, 0), gapCount(k + 1, 0);
        for (int i = 0; i < pairs; i++) {
            int low = min(nums[i], nums[n - 1 - i]);
            int high = max(nums[i], nums[n - 1 - i]);
            reachCount[max(high, k - low)]++;
            gapCount[high - low]++;
        }
        int best = 2 * pairs;
        int reachable = 0;
        for (int x = k; x >= 0; x--) {
            reachable += reachCount[x];
            best = min(best, 2 * pairs - reachable - gapCount[x]);
        }
        return best;
    }
};
