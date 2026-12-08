#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long findTheArrayConcVal(vector<int>& nums) {
        long long total = 0;
        int left = 0;
        int right = (int)nums.size() - 1;
        while (left < right) {
            total += stoll(to_string(nums[left]) + to_string(nums[right]));
            left++;
            right--;
        }
        if (left == right) total += nums[left];
        return total;
    }
};
