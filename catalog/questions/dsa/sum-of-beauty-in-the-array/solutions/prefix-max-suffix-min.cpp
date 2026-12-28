#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int sumOfBeauties(vector<int>& nums) {
        int n = nums.size();
        // largest[i] is the largest value before index i. Slot 0 is never used.
        vector<int> largest(n);
        int high = nums[0];
        for (int i = 0; i < n; i++) {
            largest[i] = high;
            high = max(high, nums[i]);
        }
        // smallest[j] is the smallest value after index j. The last slot is never used.
        vector<int> smallest(n);
        int low = nums[n - 1];
        for (int j = n - 1; j >= 0; j--) {
            smallest[j] = low;
            low = min(low, nums[j]);
        }

        int total = 0;
        for (int k = 1; k < n - 1; k++) {
            int x = nums[k];
            int score = 0;
            if (largest[k] < x && x < smallest[k]) {
                score = 2;
            } else if (nums[k - 1] < x && x < nums[k + 1]) {
                score = 1;
            }
            total += score;
        }
        return total;
    }
};
