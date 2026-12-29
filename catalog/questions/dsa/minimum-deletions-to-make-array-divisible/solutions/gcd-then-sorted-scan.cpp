#include <vector>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, vector<int>& numsDivide) {
        // A value divides every number in numsDivide exactly when it divides their greatest common divisor.
        int divisor = 0;
        for (int target : numsDivide) divisor = gcd(divisor, target);
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int deleted = 0;
        for (int value : ordered) {
            int left = divisor % value;
            if (left == 0) return deleted;
            deleted++;
        }
        return -1;
    }
};
