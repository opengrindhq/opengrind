#include <vector>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, vector<int>& numsDivide) {
        // A value divides every number in numsDivide exactly when it divides their greatest common divisor.
        int divisor = 0;
        for (int value : numsDivide) divisor = gcd(divisor, value);
        sort(nums.begin(), nums.end());
        int deleted = 0;
        for (int value : nums) {
            if (divisor % value == 0) return deleted;
            deleted++;
        }
        return -1;
    }
};
