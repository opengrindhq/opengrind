#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& points, int m) {
        int n = points.size();
        const long long NONE = -(1LL << 62);  // a pick that isn't possible
        long long cap = (long long)m + 1;     // a cell needing more than m landings can never get them
        long long top = *max_element(points.begin(), points.end());

        auto fits = [&](long long target) -> bool {
            // landings each cell needs, then what the straight walk leaves short before the end and from it on
            vector<long long> need(n), shortBefore(n), shortAfter(n);
            for (int i = 0; i < n; i++) {
                need[i] = min(cap, (target + points[i] - 1) / points[i]);
                shortBefore[i] = need[i] > 1 ? need[i] - 1 : 0;
                shortAfter[i] = need[i] > 2 ? need[i] - 2 : 0;
            }
            shortAfter[n - 1] = shortBefore[n - 1];
            // the heaviest pick with no two neighbours, on cells i to n - 1, with cell i skipped or taken
            vector<long long> rightSkip(n + 1, 0), rightTake(n + 1, NONE);
            for (int i = n - 1; i >= 0; i--) {
                rightSkip[i] = max(rightSkip[i + 1], rightTake[i + 1]);
                rightTake[i] = shortAfter[i] + rightSkip[i + 1];
            }
            // the same for cells 0 to end - 1, with cell end - 1 skipped or taken
            long long leftSkip = 0, leftTake = NONE;
            for (int end = 0; end < n; end++) {
                long long straight = 2LL * n - 1 - end;
                // neighbours end - 1 and end are never both taken
                long long noneTaken = leftSkip + rightSkip[end];
                long long leftTaken = leftTake + rightSkip[end];
                long long rightTaken = leftSkip + rightTake[end];
                long long bounces = max(noneTaken, max(leftTaken, rightTaken));
                long long moves = straight + 2 * bounces;
                if (moves <= m) return true;
                long long nextSkip = max(leftSkip, leftTake);
                long long own = shortBefore[end];  // the cell at the end joins the left side
                long long nextTake = leftSkip + own;
                leftSkip = nextSkip;
                leftTake = nextTake;
            }
            return false;
        };

        long long lo = 0, hi = (long long)m * top / n + 1;  // the lowest score never beats the average
        while (hi - lo > 1) {
            long long mid = (lo + hi) / 2;
            if (fits(mid)) lo = mid;
            else hi = mid;
        }
        return lo;
    }
};
