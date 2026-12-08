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
            if ((int)chosen.size() == k) {
                best = max(best, current);
                return;
            }
            for (int i = start; i < n; i++) {
                if (n - i < k - (int)chosen.size()) break;
                int next = current;
                for (int j : chosen) next = min(next, dist[i][j]);
                if (next <= best) continue;
                chosen.push_back(i);
                search(i + 1, next);
                chosen.pop_back();
            }
        };
        search(0, INT_MAX);
        return best;
    }
};
