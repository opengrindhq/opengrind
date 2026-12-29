#include <vector>
using namespace std;

class Solution {
public:
    bool hasLongPath(int n, vector<vector<int>>& edges, int s, int k) {
        this->n = n;
        this->k = k;
        weight.assign(n, vector<int>(n, -1));
        for (auto& e : edges) {
            weight[e[0]][e[1]] = e[2];
            weight[e[1]][e[0]] = e[2];
        }
        onPath.assign(n, false);
        return walk(s, 0);
    }

private:
    int n = 0, k = 0;
    vector<vector<int>> weight;
    vector<bool> onPath;

    // The path stands at v and is `total` long. A vertex is marked while the path uses it, then freed.
    bool walk(int v, int total) {
        if (total > k) return true;
        onPath[v] = true;
        for (int u = 0; u < n; u++) {
            if (weight[v][u] < 0 || onPath[u]) continue;
            int length = weight[v][u];
            if (walk(u, total + length)) return true;
        }
        onPath[v] = false;
        return false;
    }
};
