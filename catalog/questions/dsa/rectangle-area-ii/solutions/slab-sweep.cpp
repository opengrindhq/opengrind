#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int rectangleArea(vector<vector<int>>& rectangles) {
        const long long MOD = 1000000007LL;
        set<int> edges;
        for (auto& r : rectangles) {
            edges.insert(r[0]);
            edges.insert(r[2]);
        }
        vector<int> xs(edges.begin(), edges.end());
        long long total = 0;
        for (size_t i = 0; i + 1 < xs.size(); i++) {
            int left = xs[i], right = xs[i + 1];
            vector<pair<int, int>> spans;
            for (auto& r : rectangles) {
                if (r[0] <= left && right <= r[2]) {
                    spans.push_back(make_pair(r[1], r[3]));
                }
            }
            sort(spans.begin(), spans.end());
            long long covered = 0;
            bool active = false;
            int low = 0, high = 0;
            for (auto& s : spans) {
                if (!active || s.first > high) {
                    if (active) covered += high - low;
                    low = s.first;
                    high = s.second;
                    active = true;
                } else {
                    high = max(high, s.second);
                }
            }
            if (active) covered += high - low;
            total = (total + (long long)(right - left) * covered) % MOD;
        }
        return (int)total;
    }
};
