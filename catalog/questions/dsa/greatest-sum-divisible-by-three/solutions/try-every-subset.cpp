#include <vector>
using namespace std;

class Solution {
public:
    int maxSumDivThree(vector<int>& nums) {
        // Try every subset, and keep the largest sum that divides by three.
        int n = nums.size();
        int best = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            // Bit i of mask says whether nums[i] is taken.
            vector<int> taken;
            int total = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    taken.push_back(nums[i]);
                    total += nums[i];
                }
            }
            int left = total % 3;
            if (left == 0 && total > best) best = total;
        }
        return best;
    }
};
