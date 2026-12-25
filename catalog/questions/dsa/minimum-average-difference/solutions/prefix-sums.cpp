#include <vector>
#include <numeric>
#include <cmath>
#include <climits>

using namespace std;

class Solution {
public:
    int minimumAverageDifference(vector<int>& nums) {
        int n = nums.size();
        long long totalSum = 0;
        for (int x : nums) {
            totalSum += x;
        }

        long long leftSum = 0;
        long long minDiff = LLONG_MAX;
        int bestIndex = 0;

        for (int i = 0; i < n; i++) {
            leftSum += nums[i];
            // What isn't on the left is on the right.
            long long rightSum = totalSum - leftSum;
            int leftCount = i + 1;
            int rightCount = n - leftCount;

            long long leftAvg = leftSum / leftCount;
            // The average of no numbers is 0.
            long long rightAvg = rightCount > 0 ? rightSum / rightCount : 0;

            long long diff = llabs(leftAvg - rightAvg);
            if (diff < minDiff) {
                minDiff = diff;
                bestIndex = i;
            }
        }
        return bestIndex;
    }
};
