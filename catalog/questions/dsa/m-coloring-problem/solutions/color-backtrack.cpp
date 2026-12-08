#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool paint(int v, int used, int n, int m, const vector<vector<int>>& neighbors, vector<int>& color) {
        if (v == n) return true;
        for (int c = 0; c < min(m, used + 1); c++) {
            bool clash = false;
            for (int u : neighbors[v]) {
                if (color[u] == c) {
                    clash = true;
                    break;
                }
            }
            if (clash) continue;
            color[v] = c;
            if (paint(v + 1, max(used, c + 1), n, m, neighbors, color)) return true;
            color[v] = -1;
        }
        return false;
    }

    bool canColor(int n, vector<vector<int>>& edges, int m) {
        vector<vector<int>> neighbors(n);
        for (auto& e : edges) {
            neighbors[e[0]].push_back(e[1]);
            neighbors[e[1]].push_back(e[0]);
        }
        vector<int> color(n, -1);
        return paint(0, 0, n, m, neighbors, color);
    }
};
