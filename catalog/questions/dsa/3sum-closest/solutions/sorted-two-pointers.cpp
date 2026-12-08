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
        for (int i = 0; i + 2 < n; i++) {
            int left = i + 1, right = n - 1;
            while (left < right) {
                int total = values[i] + values[left] + values[right];
                if (abs(total - target) < abs(best - target)) best = total;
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
