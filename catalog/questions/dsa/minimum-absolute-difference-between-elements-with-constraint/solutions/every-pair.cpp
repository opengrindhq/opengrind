#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minAbsoluteDifference(vector<int>& nums, int x) {
        int gap = max(x, 1);  // a position never pairs with itself
        int best = INT_MAX;
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int first = i + gap;  // the first position far enough after i
            for (int j = first; j < n; j++) {
                best = min(best, abs(nums[i] - nums[j]));
            }
        }
        return best;
    }
};
