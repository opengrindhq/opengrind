#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<int>& nums, int target) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        int count = 0;
        int left = 0, right = (int)values.size() - 1;
        while (left < right) {
            if (values[left] + values[right] < target) {
                count += right - left;
                left++;
            } else {
                right--;
            }
        }
        return count;
    }
};
