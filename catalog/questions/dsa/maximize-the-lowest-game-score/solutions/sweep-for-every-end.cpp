#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxScore(vector<int>& points, int m) {
        int n = points.size();
        if (m < n) return 0;  // too few moves to land on every cell

        auto fits = [&](long long target, int end) -> bool {
            // the straight walk: right to the last cell, then back to the end
            long long straight = 2LL * n - 1 - end;
            vector<long long> walk(n), need(n);
            for (int i = 0; i < n; i++) {
                walk[i] = (i < end || i == n - 1) ? 1 : 2;
                // landings each cell needs: the target divided by its points, rounded up
                need[i] = (target + points[i] - 1) / points[i];
            }
            vector<long long> lands = walk;
            long long bounces = 0;
            for (int i = 0; i < n; i++) {
                if (lands[i] < need[i]) {
                    long long shortBy = need[i] - lands[i];
                    // every cell to the left is settled, so bounce with the right neighbour if there is one
                    int partner = i < n - 1 ? i + 1 : i - 1;
                    lands[i] += shortBy;
                    lands[partner] += shortBy;
                    bounces += shortBy;
                    long long moves = straight + 2 * bounces;
                    if (moves > m) return false;
                }
            }
            return straight + 2 * bounces <= m;
        };

        long long best = *min_element(points.begin(), points.end());  // walking straight across already gives this
        while (true) {
            long long target = best + 1;
            bool found = false;
            for (int end = n - 1; end >= 0; end--) {
                if (fits(target, end)) {
                    found = true;
                    break;
                }
            }
            if (!found) return best;
            best = target;
        }
    }
};
