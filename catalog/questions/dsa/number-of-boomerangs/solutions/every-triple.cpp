#include <vector>
using namespace std;

class Solution {
    int squared(const vector<int>& p, const vector<int>& q) {
        int dx = p[0] - q[0], dy = p[1] - q[1];
        return dx * dx + dy * dy;
    }

public:
    int numberOfBoomerangs(vector<vector<int>>& points) {
        int count = 0;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                for (int k = 0; k < n; k++) {
                    if (i != j && i != k && j != k) {
                        int toJ = squared(points[i], points[j]);
                        int toK = squared(points[i], points[k]);
                        if (toJ == toK) count++;
                    }
                }
            }
        }
        return count;
    }
};
