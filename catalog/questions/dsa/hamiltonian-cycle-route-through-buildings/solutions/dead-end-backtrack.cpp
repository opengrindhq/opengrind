#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> hamiltonianRoute(vector<int>& xs, vector<int>& ys, vector<vector<int>>& adjacent) {
        int n = xs.size();
        int full = (1 << n) - 1;
        vector<vector<char>> dead(1 << n, vector<char>(n, 0));
        vector<int> path = {0};
        function<bool(int, int)> extend = [&](int node, int mask) -> bool {
            if (mask == full) return adjacent[node][0] == 1;
            bool known = dead[mask][node];
            // Unused buildings one road away. A state that already failed has none worth trying.
            vector<int> roads;
            for (int b = 0; b < n && !known; b++) {
                if (((mask >> b) & 1) == 0 && adjacent[node][b] == 1) roads.push_back(b);
            }
            for (int nxt : roads) {
                path.push_back(nxt);
                if (extend(nxt, mask | (1 << nxt))) return true;
                path.pop_back();
            }
            dead[mask][node] = 1;
            return false;
        };
        if (!extend(0, 1)) return vector<vector<int>>{vector<int>{-1}};
        path.push_back(0);
        vector<vector<int>> route;
        for (int i : path) route.push_back({xs[i], ys[i]});
        return route;
    }
};
