#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long findTheArrayConcVal(vector<int>& nums) {
        int left = 0, right = (int)nums.size() - 1;
        long long total = 0;
        while (left < right) {
            string front = to_string(nums[left]), back = to_string(nums[right]);
            string joined = front + back;
            total += stoll(joined);
            left++;
            right--;
        }
        if (left == right) total += nums[left];  // one number is left, with no partner
        return total;
    }
};
