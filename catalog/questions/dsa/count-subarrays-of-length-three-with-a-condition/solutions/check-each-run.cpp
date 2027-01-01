#include <vector>
using namespace std;

class Solution {
public:
    int countSubarrays(vector<int>& nums) {
        int count = 0;
        for (size_t i = 0; i + 2 < nums.size(); i++) {
            int first = nums[i], middle = nums[i + 1], third = nums[i + 2];
            int ends = first + third;
            int doubled = 2 * ends;
            if (doubled == middle) count++;
        }
        return count;
    }
};
