#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool validSquare(vector<int>& p1, vector<int>& p2, vector<int>& p3, vector<int>& p4) {
        vector<vector<int>> points = {p1, p2, p3, p4};
        vector<long long> dists;
        for (int i = 0; i < 4; i++) {
            for (int j = i + 1; j < 4; j++) {
                const vector<int>& p = points[i];
                const vector<int>& q = points[j];
                long long dx = p[0] - q[0];
                long long dy = p[1] - q[1];
                long long squared = dx * dx + dy * dy;  // squared, so no square roots are needed
                dists.push_back(squared);
            }
        }
        sort(dists.begin(), dists.end());
        long long side = dists[0];
        bool sidesMatch = side > 0 && side == dists[1] && side == dists[2] && side == dists[3];
        bool firstDiagonalFits = dists[4] == 2 * side;
        bool secondDiagonalFits = dists[5] == 2 * side;
        return sidesMatch && firstDiagonalFits && secondDiagonalFits;
    }
};
