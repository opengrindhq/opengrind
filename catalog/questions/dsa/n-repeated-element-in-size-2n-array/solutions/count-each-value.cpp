#include <vector>
using namespace std;

class Solution {
public:
    int repeatedNTimes(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int x = nums[i];
            int count = 0; // reads the whole array
            for (int y : nums) {
                if (y == x) count++;
            }
            if (count > 1) return x;
        }
        return -1;
    }
};
