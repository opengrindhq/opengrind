#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countElements(vector<int>& nums) {
        int lowest = nums[0], highest = nums[0];
        for (int x : nums) {
            lowest = min(lowest, x);
            highest = max(highest, x);
        }
        int count = 0;
        for (int x : nums) {
            if (x > lowest && x < highest) count++;
        }
        return count;
    }
};
