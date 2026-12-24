#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findUnsortedSubarray(vector<int>& nums) {
        int n = nums.size();
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int left = 0;
        while (left < n && nums[left] == ordered[left]) left++;
        if (left == n) return 0;
        int right = n - 1;
        while (nums[right] == ordered[right]) right--;
        return right - left + 1;
    }
};
