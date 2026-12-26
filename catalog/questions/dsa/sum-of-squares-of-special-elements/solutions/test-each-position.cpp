#include <vector>
using namespace std;

class Solution {
public:
    int sumOfSquares(vector<int>& nums) {
        int n = nums.size();
        int total = 0;
        for (int position = 1; position <= n; position++) {
            int value = nums[position - 1];
            int remainder = n % position;
            if (remainder == 0) total += value * value;
        }
        return total;
    }
};
