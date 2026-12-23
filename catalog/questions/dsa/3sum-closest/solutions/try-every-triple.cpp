#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int threeSumClosest(vector<int>& nums, int target) {
        int n = nums.size();
        int best = 0, bestGap = INT_MAX;
        for (int i = 0; i < n - 2; i++) {
            for (int j = i + 1; j < n - 1; j++) {
                for (int k = j + 1; k < n; k++) {
                    int total = nums[i] + nums[j] + nums[k];
                    int gap = abs(total - target);
                    if (gap < bestGap) {
                        best = total;
                        bestGap = gap;
                    }
                }
            }
        }
        return best;
    }
};
