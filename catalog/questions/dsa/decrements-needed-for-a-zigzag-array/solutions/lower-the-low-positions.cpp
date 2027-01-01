#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int movesToMakeZigzag(vector<int>& nums) {
        int n = nums.size();
        int best = INT_MAX;
        for (int lowStart = 0; lowStart <= 1; lowStart++) {
            int total = 0;
            for (int i = lowStart; i < n; i += 2) {
                int smaller = INT_MAX;
                if (i > 0) smaller = min(smaller, nums[i - 1]);
                if (i + 1 < n) smaller = min(smaller, nums[i + 1]);
                if (smaller != INT_MAX) {
                    int target = smaller - 1;
                    int drop = max(0, nums[i] - target);
                    total += drop;
                }
            }
            best = min(best, total);
        }
        return best;
    }
};
