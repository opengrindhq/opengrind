#include <vector>
using namespace std;

class Solution {
public:
    int findMin(vector<int>& nums) {
        int smallest = nums[0];
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value < smallest) {
                smallest = value;
            }
        }
        return smallest;
    }
};
