#include <vector>

class Solution {
public:
    int minOperations(std::vector<int>& nums, int x) {
        int n = (int)nums.size();
        std::vector<int> prefix(n + 1, 0);  // prefix[k] is the sum of the first k values
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];

        int best = -1;
        for (int left = 0; left <= n; left++) {
            if (prefix[left] > x) break;
            int start = left;  // what is left over starts here
            int need = x - prefix[left];
            int takenRight = 0;
            for (int right = 0; right <= n - start; right++) {
                int firstRight = n - right;  // the values from here on are taken from the right
                if (right > 0) takenRight += nums[firstRight];
                if (takenRight == need) {
                    int ops = left + right;
                    if (best == -1 || ops < best) best = ops;
                }
                if (takenRight > need) break;
            }
        }
        return best;
    }
};
