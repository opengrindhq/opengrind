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
            long long width = right - left;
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
                int y1 = s.first, y2 = s.second;
                if (!active || y1 > high) {
                    if (active) covered += high - low;
                    low = y1;
                    high = y2;
                    active = true;
                } else {
                    high = max(high, y2);
                }
            }
            if (active) covered += high - low;
            long long stripArea = width * covered;
            total = (total + stripArea) % MOD;
        }
        return (int)total;
    }
};
