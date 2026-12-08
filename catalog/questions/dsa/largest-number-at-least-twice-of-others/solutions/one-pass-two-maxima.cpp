#include <vector>
using namespace std;

class Solution {
public:
    int dominantIndex(vector<int>& nums) {
        int largestIndex = 0;
        int largest = -1;
        int second = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] > largest) {
                second = largest;
                largest = nums[i];
                largestIndex = i;
            } else if (nums[i] > second) {
                second = nums[i];
            }
        }
        return largest >= 2 * second ? largestIndex : -1;
    }
};
