#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(vector<int>& nums) {
        int lowest = INT_MAX, second = INT_MAX;
        for (int i = 1; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value < lowest) {
                second = lowest;
                lowest = value;
            } else if (value < second) {
                second = value;
            }
        }
        int total = nums[0] + lowest + second;
        return total;
    }
};
