#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int minDays(vector<vector<int>>& points, int k) {
        int n = points.size();
        vector<int> us(n), vs(n);
        for (int i = 0; i < n; i++) {
            us[i] = points[i][0] + points[i][1];
            vs[i] = points[i][0] - points[i][1];
        }
        int offU[3] = {0, 1, 0};
        int offV[3] = {0, 0, 1};
        auto reachable = [&](int days) {
            for (int pu : us)
                for (int qv : vs)
                    for (int t = 0; t < 3; t++) {
                        int cu = pu - days + offU[t];
                        int cv = qv - days + offV[t];
                        if ((cu - cv) % 2 != 0) continue;
                        int x = (cu + cv) / 2, y = (cu - cv) / 2;
                        int count = 0;
                        for (auto& p : points)
                            if (abs(x - p[0]) + abs(y - p[1]) <= days) count++;
                        if (count >= k) return true;
                    }
            return false;
        };
        int lo = 0, hi = 80000;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (reachable(mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
