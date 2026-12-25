using namespace std;

class Solution {
public:
    int maxValue(int n, int index, int maxSum) {
        // The smallest total with v at index.
        auto minSum = [&](long long v) -> long long {
            long long total = v;
            long long leftCount = index;
            if (v - 1 >= leftCount) {
                total += (v - 1 + v - leftCount) * leftCount / 2;
            } else {
                long long ones = leftCount - (v - 1);
                total += v * (v - 1) / 2 + ones;
            }

            long long rightCount = n - 1 - index;
            if (v - 1 >= rightCount) {
                total += (v - 1 + v - rightCount) * rightCount / 2;
            } else {
                long long ones = rightCount - (v - 1);
                total += v * (v - 1) / 2 + ones;
            }
            return total;
        };

        long long lo = 1, hi = maxSum;
        int ans = 1;
        while (lo <= hi) {
            long long mid = lo + (hi - lo) / 2;
            long long needed = minSum(mid);
            if (needed <= maxSum) {
                ans = mid;
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        return ans;
    }
};
