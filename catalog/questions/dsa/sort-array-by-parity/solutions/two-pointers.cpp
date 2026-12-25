#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortArrayByParity(vector<int>& nums) {
        int left = 0, right = (int)nums.size() - 1;
        while (left < right) {
            int front = nums[left], back = nums[right];
            if (front % 2 == 0) {
                left++;
            } else if (back % 2 == 1) {
                right--;
            } else {
                // An odd number on the left and an even one on the right: each is on the side the other needs.
                nums[left] = back;
                nums[right] = front;
                left++;
                right--;
            }
        }
        return nums;
    }
};
