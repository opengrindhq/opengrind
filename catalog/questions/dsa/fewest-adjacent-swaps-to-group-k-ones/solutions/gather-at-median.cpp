#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMoves(vector<int>& nums, int k) {
        // The one at position p has zeros.size() ones before it, so the other cells before it are zeros.
        vector<long long> zeros;
        for (int p = 0; p < (int)nums.size(); p++) {
            if (nums[p] == 1) zeros.push_back(p - (long long)zeros.size());
        }
        int count = zeros.size();
        vector<long long> pref(count + 1, 0);  // pref[j] is the total of the first j counts
        for (int j = 0; j < count; j++) pref[j + 1] = pref[j] + zeros[j];

        long long best = LLONG_MAX;
        for (int i = 0; i + k <= count; i++) {
            int mid = i + k / 2;
            long long level = zeros[mid];  // the middle one stays where it is
            int leftCount = mid - i;
            int rightCount = i + k - 1 - mid;
            long long leftSum = pref[mid] - pref[i];
            long long rightSum = pref[i + k] - pref[mid + 1];
            long long left = level * leftCount - leftSum;  // swaps for the ones before the middle
            long long right = rightSum - level * rightCount;  // swaps for the ones after it
            best = min(best, left + right);
        }
        return best;
    }
};
