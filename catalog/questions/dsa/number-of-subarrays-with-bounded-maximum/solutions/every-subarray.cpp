#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int numSubarrayBoundedMax(vector<int>& nums, int left, int right) {
        int total = 0;
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            int largest = -1;
            for (int end = start; end < n; end++) {
                largest = max(largest, nums[end]);
                if (left <= largest && largest <= right) total++;
            }
        }
        return total;
    }
};
