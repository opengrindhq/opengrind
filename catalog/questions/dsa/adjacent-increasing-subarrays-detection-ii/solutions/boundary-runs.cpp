#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreasingSubarrays(vector<int>& nums) {
        int n = (int)nums.size();
        // ending[i]: length of the strictly increasing run that ends at position i.
        vector<int> ending(n, 1);
        for (int i = 1; i < n; i++) {
            if (nums[i - 1] < nums[i]) {
                ending[i] = ending[i - 1] + 1;
            }
        }
        // starting[i]: length of the strictly increasing run that starts at position i.
        vector<int> starting(n, 1);
        for (int j = n - 2; j >= 0; j--) {
            if (nums[j] < nums[j + 1]) {
                starting[j] = starting[j + 1] + 1;
            }
        }
        int best = 0;
        for (int cut = 1; cut < n; cut++) {
            int left = ending[cut - 1];
            int right = starting[cut];
            // The second block starts at position cut, so one run ends just before the cut and one starts there.
            // Both blocks must fit, so the shorter run decides.
            int k = min(left, right);
            best = max(best, k);
        }
        return best;
    }
};
