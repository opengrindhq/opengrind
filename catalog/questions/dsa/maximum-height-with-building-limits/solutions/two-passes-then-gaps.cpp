#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maxBuilding(int n, vector<vector<int>>& restrictions) {
        vector<pair<long long, long long>> limits = {{1, 0}};
        for (auto& r : restrictions) limits.push_back({r[0], r[1]});
        sort(limits.begin(), limits.end());
        int m = limits.size();
        vector<long long> ids(m), caps(m);
        for (int k = 0; k < m; k++) {
            ids[k] = limits[k].first;
            caps[k] = limits[k].second;
        }
        for (int k = 1; k < m; k++) caps[k] = min(caps[k], caps[k - 1] + ids[k] - ids[k - 1]);
        for (int k = m - 2; k >= 0; k--) caps[k] = min(caps[k], caps[k + 1] + ids[k + 1] - ids[k]);
        long long best = caps[m - 1] + (n - ids[m - 1]);
        for (int k = 0; k + 1 < m; k++) {
            best = max(best, (caps[k] + caps[k + 1] + ids[k + 1] - ids[k]) / 2);
        }
        return (int)best;
    }
};
