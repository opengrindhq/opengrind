#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinArrowShots(vector<vector<int>>& points) {
        sort(points.begin(), points.end(), [](const vector<int>& p, const vector<int>& q) {
            return p[1] < q[1];
        });
        int arrows = 0;
        bool shot = false;
        long long lastShot = 0;
        for (const vector<int>& balloon : points) {
            if (!shot || balloon[0] > lastShot) {
                arrows++;
                lastShot = balloon[1];
                shot = true;
            }
        }
        return arrows;
    }
};
