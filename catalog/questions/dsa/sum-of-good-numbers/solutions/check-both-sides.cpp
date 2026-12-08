#include <vector>
using namespace std;

class Solution {
public:
    int sumOfGoodNumbers(vector<int>& nums, int k) {
        int n = nums.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            bool beforeOk = i - k < 0 || nums[i] > nums[i - k];
            bool afterOk = i + k >= n || nums[i] > nums[i + k];
            if (beforeOk && afterOk) total += nums[i];
        }
        return total;
    }
};
