#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int sumOfBeauties(vector<int>& nums) {
        int n = nums.size();
        // largest[i] is the largest value before index i.
        vector<int> largest(n), smallest(n);
        int best = nums[0];
        for (int i = 0; i < n; i++) {
            largest[i] = best;
            best = max(best, nums[i]);
        }
        // smallest[i] is the smallest value after index i.
        best = nums[n - 1];
        for (int i = n - 1; i >= 0; i--) {
            smallest[i] = best;
            best = min(best, nums[i]);
        }

        int total = 0;
        for (int i = 1; i < n - 1; i++) {
            int x = nums[i];
            if (largest[i] < x && x < smallest[i]) {
                total += 2;
            } else if (nums[i - 1] < x && x < nums[i + 1]) {
                total += 1;
            }
        }
        return total;
    }
};
