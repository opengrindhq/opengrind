#include <climits>
#include <cstdlib>
#include <vector>

using namespace std;

class Solution {
public:
    int minimumAverageDifference(vector<int>& nums) {
        int n = nums.size();
        long long minDiff = LLONG_MAX;
        int bestIndex = 0;

        for (int i = 0; i < n; i++) {
            int leftCount = i + 1;
            int rightCount = n - leftCount;
            // Copy out each part and add it up from scratch.
            vector<int> left(nums.begin(), nums.begin() + leftCount);
            vector<int> right(nums.begin() + leftCount, nums.end());
            long long leftSum = sum(left);
            long long rightSum = sum(right);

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

private:
    long long sum(const vector<int>& part) {
        long long total = 0;
        for (int x : part) {
            total += x;
        }
        return total;
    }
};
