#include <algorithm>
#include <limits>
#include <vector>
using namespace std;

class Solution {
public:
    int numberOfPairs(vector<vector<int>>& points) {
        vector<vector<int>> pts = points;
        sort(pts.begin(), pts.end(), [](const vector<int>& p, const vector<int>& q) {
            return p[0] != q[0] ? p[0] < q[0] : p[1] > q[1];
        });
        int n = pts.size();
        int count = 0;
        for (int i = 0; i < n; i++) {
            long long top = numeric_limits<long long>::min();
            int ay = pts[i][1];
            for (int j = i + 1; j < n; j++) {
                int by = pts[j][1];
                if (by > ay) continue;
                if (by > top) {
                    count++;
                    top = by;
                }
            }
        }
        return count;
    }
};
