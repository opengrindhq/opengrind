#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findNonMinOrMax(vector<int>& nums) {
        int low = *min_element(nums.begin(), nums.end());
        int high = *max_element(nums.begin(), nums.end());
        for (int x : nums) {
            // Strictly between the two extremes: neither the smallest nor the largest.
            if (x > low && x < high) {
                return x;
            }
        }
        return -1;
    }
};
