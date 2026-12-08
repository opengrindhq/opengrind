#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findUnsortedSubarray(vector<int>& nums) {
        int n = nums.size();
        int right = -1;
        int biggest = nums[0];
        for (int i = 0; i < n; i++) {
            if (nums[i] < biggest) right = i;
            biggest = max(biggest, nums[i]);
        }
        if (right == -1) return 0;

        int left = -1;
        int smallest = nums[n - 1];
        for (int i = n - 1; i >= 0; i--) {
            if (nums[i] > smallest) left = i;
            smallest = min(smallest, nums[i]);
        }
        return right - left + 1;
    }
};
