#include <unordered_set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countUnguarded(int m, int n, vector<vector<int>>& guards, vector<vector<int>>& walls) {
        // A cell is kept as one number: row * n + column.
        unordered_set<int> guardSet, wallSet;
        for (auto& g : guards) guardSet.insert(g[0] * n + g[1]);
        for (auto& w : walls) wallSet.insert(w[0] * n + w[1]);
        const int dr[4] = {1, -1, 0, 0};
        const int dc[4] = {0, 0, 1, -1};
        int count = 0;
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                vector<pair<int, int>> stops;  // where each look from this cell ended
                bool guarded = false;
                if (guardSet.count(r * n + c) || wallSet.count(r * n + c)) continue;
                for (int d = 0; d < 4 && !guarded; d++) {
                    int rr = r + dr[d], cc = c + dc[d];
                    while (rr >= 0 && rr < m && cc >= 0 && cc < n &&
                           !wallSet.count(rr * n + cc) && !guardSet.count(rr * n + cc)) {
                        rr += dr[d];
                        cc += dc[d];
                    }
                    stops.push_back({rr, cc});
                    bool inside = rr >= 0 && rr < m && cc >= 0 && cc < n;
                    if (inside && guardSet.count(rr * n + cc)) guarded = true;
                }
                if (!guarded) count++;
            }
        }
        return count;
    }
};
