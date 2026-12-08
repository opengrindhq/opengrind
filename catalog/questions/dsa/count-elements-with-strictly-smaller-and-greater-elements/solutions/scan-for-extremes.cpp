#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countElements(vector<int>& nums) {
        int lowest = *min_element(nums.begin(), nums.end());
        int highest = *max_element(nums.begin(), nums.end());
        int count = 0;
        for (int x : nums) {
            if (x > lowest && x < highest) count++;
        }
        return count;
    }
};
