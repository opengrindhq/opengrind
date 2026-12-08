#include <vector>
using namespace std;

class Solution {
public:
    int sumOfSquares(vector<int>& nums) {
        int n = nums.size();
        int total = 0;
        for (int position = 1; position <= n; position++) {
            if (n % position == 0) total += nums[position - 1] * nums[position - 1];
        }
        return total;
    }
};
