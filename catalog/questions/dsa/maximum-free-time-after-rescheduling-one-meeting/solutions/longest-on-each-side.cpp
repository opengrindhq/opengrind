#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFreeTime(int eventTime, vector<int>& startTime, vector<int>& endTime) {
        int n = startTime.size();
        // Gap j opens when meeting j - 1 ends and closes when meeting j starts.
        vector<int> freeTime(n + 1);
        for (int j = 0; j <= n; j++) {
            int gapFrom = j == 0 ? 0 : endTime[j - 1];
            int gapTo = j == n ? eventTime : startTime[j];
            freeTime[j] = gapTo - gapFrom;
        }

        // rightMax[k]: the longest gap to the right of meeting k, leaving out the one that touches it
        vector<int> rightMax(n, 0);
        for (int k = n - 2; k >= 0; k--) {
            int touching = k + 1, enters = k + 2;  // gap touching is beside meeting k, so gap enters is the first that counts
            rightMax[k] = max(rightMax[touching], freeTime[enters]);
        }

        int best = 0;
        int leftMax = 0;  // the longest gap to the left of meeting i, leaving out the one that touches it
        for (int i = 0; i < n; i++) {
            int after = i + 1;  // meeting i stands between gap i and gap after
            int length = endTime[i] - startTime[i];
            int room = max(leftMax, rightMax[i]);
            int sides = freeTime[i] + freeTime[after];
            int opened = length <= room ? sides + length : sides;
            best = max(best, opened);
            leftMax = max(leftMax, freeTime[i]);
        }
        return best;
    }
};
