#include <vector>
using namespace std;

class Solution {
public:
    vector<int> reverseArray(vector<int>& nums) {
        int left = 0, right = (int)nums.size() - 1;
        while (left < right) {
            int first = nums[left], last = nums[right];
            nums[left] = last;
            nums[right] = first;
            left++;
            right--;
        }
        return nums;
    }
};
