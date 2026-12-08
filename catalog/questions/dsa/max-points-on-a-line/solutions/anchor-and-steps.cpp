#include <cstdlib>
#include <unordered_map>
#include <vector>
using namespace std;

static int gcdOf(int a, int b) {
    while (b != 0) {
        int t = a % b;
        a = b;
        b = t;
    }
    return a;
}

class Solution {
public:
    int maxPoints(vector<vector<int>>& points) {
        int n = points.size();
        int best = min(n, 2);
        for (int i = 0; i < n; i++) {
            unordered_map<long long, int> steps;
            for (int j = 0; j < n; j++) {
                if (j == i) continue;
                int dx = points[j][0] - points[i][0];
                int dy = points[j][1] - points[i][1];
                if (dx < 0 || (dx == 0 && dy < 0)) {
                    dx = -dx;
                    dy = -dy;
                }
                int g = gcdOf(abs(dx), abs(dy));
                long long key = (long long)(dx / g) * 100000LL + (dy / g);
                steps[key]++;
            }
            for (auto& entry : steps) {
                best = max(best, entry.second + 1);
            }
        }
        return best;
    }
};
