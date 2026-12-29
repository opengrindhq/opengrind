#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSum(vector<int>& nums) {
        int n = (int)nums.size();
        vector<int> digits;  // the largest digit of each number
        for (int x : nums) {
            int digit = 0;
            for (int rest = x; rest > 0; rest /= 10) {
                digit = max(digit, rest % 10);
            }
            digits.push_back(digit);
        }
        int best = -1;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = nums[i] + nums[j];
                if (digits[i] == digits[j]) {
                    best = max(best, total);
                }
            }
        }
        return best;
    }
};
