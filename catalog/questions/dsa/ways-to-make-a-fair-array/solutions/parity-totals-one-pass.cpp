#include <vector>
using namespace std;

class Solution {
public:
    int waysToMakeFair(vector<int>& nums) {
        long long totalEven = 0;
        long long totalOdd = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            if (i % 2 == 0) {
                totalEven += nums[i];
            } else {
                totalOdd += nums[i];
            }
        }
        long long leftEven = 0;
        long long leftOdd = 0;
        int count = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            long long value = nums[i];
            long long rightEven = totalEven - leftEven - (i % 2 == 0 ? value : 0);
            long long rightOdd = totalOdd - leftOdd - (i % 2 == 1 ? value : 0);
            // Values after position i move one place left, so their even and odd roles swap.
            long long evenSum = leftEven + rightOdd;
            long long oddSum = leftOdd + rightEven;
            if (evenSum == oddSum) {
                count++;
            }
            if (i % 2 == 0) {
                leftEven += value;
            } else {
                leftOdd += value;
            }
        }
        return count;
    }
};
