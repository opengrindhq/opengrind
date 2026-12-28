#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    void sortOddEven(vector<int>& nums) {
        int oddEnd = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int num = nums[i];
            if (num % 2 == 1) {
                swap(nums[oddEnd], nums[i]);
                oddEnd++;
            }
        }
        sort(nums.begin(), nums.begin() + oddEnd, greater<int>());
        sort(nums.begin() + oddEnd, nums.end());
    }
};
