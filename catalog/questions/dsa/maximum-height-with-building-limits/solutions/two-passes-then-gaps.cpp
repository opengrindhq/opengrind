#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxBuilding(int n, vector<vector<int>>& restrictions) {
        // Building 1 is fixed at height 0, so it joins the limits as well.
        vector<pair<long long, long long>> limits = {{1, 0}};
        for (auto& r : restrictions) limits.push_back({r[0], r[1]});
        sort(limits.begin(), limits.end());
        int m = limits.size();
        vector<long long> ids(m), caps(m);
        for (int k = 0; k < m; k++) {
            ids[k] = limits[k].first;
            caps[k] = limits[k].second;
        }
        // A cap may be no more than its left neighbor's cap plus the distance between them, and the same from the right.
        for (int i = 1; i < m; i++) {
            long long climb = ids[i] - ids[i - 1];
            long long fromLeft = caps[i - 1] + climb;
            caps[i] = min(caps[i], fromLeft);
        }
        for (int j = m - 2; j >= 0; j--) {
            long long back = ids[j + 1] - ids[j];
            long long fromRight = caps[j + 1] + back;
            caps[j] = min(caps[j], fromRight);
        }
        // After the last cap the row can climb to the end. Between two caps it peaks where their slopes meet.
        long long best = caps[m - 1] + (n - ids[m - 1]);
        for (int k = 0; k + 1 < m; k++) {
            long long leftCap = caps[k], rightCap = caps[k + 1];
            long long gap = ids[k + 1] - ids[k];
            long long peak = (leftCap + rightCap + gap) / 2;
            best = max(best, peak);
        }
        return (int)best;
    }
};
