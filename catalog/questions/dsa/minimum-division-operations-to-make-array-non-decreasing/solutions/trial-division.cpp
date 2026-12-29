#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int n = nums.size();
        // Each number's smallest prime factor: the first divisor from 2 up that works.
        vector<int> factors(n);
        for (int j = 0; j < n; j++) {
            int value = nums[j];
            int d = 2;
            while (d * d <= value && value % d != 0) d++;
            // No divisor up to the square root means value is prime (or 1).
            int factor = d * d <= value ? d : value;
            factors[j] = factor;
        }
        int ops = 0;
        int limit = *max_element(nums.begin(), nums.end());
        for (int i = n - 1; i >= 0; i--) {
            int x = nums[i];
            int small = factors[i];
            if (x <= limit) {
                limit = x;
            } else if (small <= limit) {
                ops++;
                limit = small;
            } else {
                return -1;
            }
        }
        return ops;
    }
};
