#include <vector>
using namespace std;

class Solution {
public:
    int twoSumLessThanK(vector<int>& nums, int k) {
        int n = (int)nums.size();
        int best = -1;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = nums[i] + nums[j];
                if (total < k && total > best) {
                    best = total;
                }
            }
        }
        return best;
    }
};
