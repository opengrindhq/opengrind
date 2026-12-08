#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int nearestValidPoint(int x, int y, vector<vector<int>>& points) {
        int bestDist = -1;
        int bestIdx = -1;
        for (int i = 0; i < (int)points.size(); i++) {
            int px = points[i][0];
            int py = points[i][1];
            if (px == x || py == y) {
                int dist = abs(px - x) + abs(py - y);
                if (bestIdx == -1 || dist < bestDist) {
                    bestDist = dist;
                    bestIdx = i;
                }
            }
        }
        return bestIdx;
    }
};
