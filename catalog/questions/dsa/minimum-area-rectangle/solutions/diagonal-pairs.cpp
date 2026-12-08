#include <cstdlib>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minAreaRect(vector<vector<int>>& points) {
        set<pair<int, int>> present;
        for (const auto& p : points) {
            present.insert({p[0], p[1]});
        }
        long long best = -1;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                // Opposite corners must differ in both x and y.
                if (x1 == x2 || y1 == y2) continue;
                if (present.count({x1, y2}) && present.count({x2, y1})) {
                    long long area = (long long)abs(x1 - x2) * abs(y1 - y2);
                    if (best < 0 || area < best) best = area;
                }
            }
        }
        return best < 0 ? 0 : (int)best;
    }
};
