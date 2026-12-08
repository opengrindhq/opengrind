#include <vector>
using namespace std;

class Solution {
public:
    long long predecessorSum(vector<int>& nums) {
        int target = nums.back();
        long long total = 0;
        for (int x : nums) {
            if (x < target) total += x;
        }
        return total;
    }
};
