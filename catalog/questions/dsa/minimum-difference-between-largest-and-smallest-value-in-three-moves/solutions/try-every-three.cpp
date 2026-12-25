#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minDifference(vector<int>& nums) {
        int n = nums.size();
        if (n <= 3) return 0;  // every value can be changed
        int best = INT_MAX;
        for (int a = 0; a < n; a++) {
            for (int b = a + 1; b < n; b++) {
                for (int c = b + 1; c < n; c++) {
                    int low = INT_MAX, high = INT_MIN;
                    for (int i = 0; i < n; i++) {
                        if (i == a || i == b || i == c) continue;
                        low = min(low, nums[i]);
                        high = max(high, nums[i]);
                    }
                    int gap = high - low;
                    best = min(best, gap);
                }
            }
        }
        return best;
    }
};
