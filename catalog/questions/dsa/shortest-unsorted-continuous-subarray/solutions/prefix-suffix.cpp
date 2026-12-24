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
        for (int j = n - 1; j >= 0; j--) {
            if (nums[j] > smallest) left = j;
            smallest = min(smallest, nums[j]);
        }
        return right - left + 1;
    }
};
