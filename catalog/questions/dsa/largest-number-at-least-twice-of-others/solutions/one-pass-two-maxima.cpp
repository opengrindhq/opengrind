#include <vector>
using namespace std;

class Solution {
public:
    int dominantIndex(vector<int>& nums) {
        int largestIndex = 0;
        int largest = -1, second = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value > largest) {
                second = largest;
                largest = value;
                largestIndex = i;
            } else if (value > second) {
                second = value;
            }
        }
        int needed = 2 * second;
        return largest >= needed ? largestIndex : -1;
    }
};
