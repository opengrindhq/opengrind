#include <vector>

using namespace std;

class Solution {
public:
    int largestSumAfterKNegations(vector<int>& nums, int k) {
        vector<int> arr(nums);
        int total = 0;
        for (int x : arr) total += x;
        for (int flip = 1; flip <= k; ++flip) {
            int min_idx = 0;
            for (int i = 1; i < (int)arr.size(); ++i) {
                if (arr[i] < arr[min_idx]) min_idx = i;
            }
            int min_val = arr[min_idx];
            arr[min_idx] = -min_val;
            total -= 2 * min_val;  // a negative min_val raises the total
        }
        return total;
    }
};
