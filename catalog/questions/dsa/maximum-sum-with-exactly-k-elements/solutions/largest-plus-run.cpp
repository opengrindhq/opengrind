#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximizeSum(vector<int>& nums, int k) {
        int largest = *max_element(nums.begin(), nums.end());
        // Each round picks the current largest, which is the value put back the round before.
        return largest * k + k * (k - 1) / 2;
    }
};
