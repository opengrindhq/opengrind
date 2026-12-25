#include <vector>

using namespace std;

class Solution {
public:
    int maxWidthOfVerticalArea(vector<vector<int>>& points) {
        int best = 0;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                int x1 = points[i][0];
                int x2 = points[j][0];
                int gap = x2 - x1;
                if (gap <= best) continue; // not a strip to the right, or too narrow to win
                int inside = pointInside(points, x1, x2);
                bool empty = inside == -1;
                if (empty) best = gap;
            }
        }
        return best;
    }

private:
    // The position of a point strictly between x1 and x2, or -1.
    int pointInside(const vector<vector<int>>& points, int x1, int x2) {
        for (int k = 0; k < (int)points.size(); k++) {
            if (x1 < points[k][0] && points[k][0] < x2) return k;
        }
        return -1;
    }
};
