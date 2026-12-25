#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSharedDigits(vector<int>& nums) {
        int n = nums.size();
        // Each set of digits is one integer: bit d is on when the number contains the digit d.
        vector<int> digitSets(n, 0);
        for (int i = 0; i < n; i++) {
            for (int rest = nums[i]; rest > 0; rest /= 10) {
                digitSets[i] |= 1 << (rest % 10);
            }
        }
        // best[i]: the longest chain that ends at nums[i]. Alone, a number is a chain of 1.
        vector<int> best(n, 1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                int shared = digitSets[i] & digitSets[j];
                if (shared != 0 && best[j] + 1 > best[i]) {
                    best[i] = best[j] + 1;
                }
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
