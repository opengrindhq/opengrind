#include <algorithm>
#include <climits>
#include <cstdlib>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxMinDistance(int side, vector<vector<int>>& points, int k) {
        int n = points.size();
        vector<vector<int>> dist(n, vector<int>(n));
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                dist[i][j] = abs(points[i][0] - points[j][0]) + abs(points[i][1] - points[j][1]);
        int best = 0;
        vector<int> chosen;
        function<void(int, int)> search = [&](int start, int current) {
            int size = chosen.size();
            if (size == k) {
                best = max(best, current);
                return;
            }
            for (int i = start; i < n; i++) {
                if (n - i < k - size) break;  // too few points left to fill the set
                int closest = INT_MAX;
                for (int j : chosen) closest = min(closest, dist[i][j]);
                int score = min(current, closest);
                if (score <= best) continue;  // more points can't raise this score
                chosen.push_back(i);
                search(i + 1, score);
                chosen.pop_back();
            }
        };
        search(0, INT_MAX);
        return best;
    }
};
