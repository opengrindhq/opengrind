#include <vector>
using namespace std;

class Solution {
public:
    void sortColors(vector<int>& nums) {
        int counts[3] = {0, 0, 0};
        for (int value : nums) {
            counts[value]++;
        }
        int k = 0;
        for (int value = 0; value < 3; value++) {
            for (int c = 0; c < counts[value]; c++) {
                nums[k] = value;
                k++;
            }
        }
    }
};
