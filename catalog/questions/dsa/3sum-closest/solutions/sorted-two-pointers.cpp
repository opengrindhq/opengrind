#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int threeSumClosest(vector<int>& nums, int target) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        int best = values[0] + values[1] + values[2];
        int bestGap = abs(best - target);
        for (int i = 0; i + 2 < n; i++) {
            int left = i + 1, right = n - 1;
            while (left < right) {
                int total = values[i] + values[left] + values[right];
                int gap = abs(total - target);
                if (gap < bestGap) {
                    best = total;
                    bestGap = gap;
                }
                if (total < target) {
                    left++;
                } else if (total > target) {
                    right--;
                } else {
                    return total;
                }
            }
        }
        return best;
    }
};
