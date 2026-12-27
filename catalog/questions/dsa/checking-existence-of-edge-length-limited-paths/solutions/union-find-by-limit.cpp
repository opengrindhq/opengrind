#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> distanceLimitedPathsExist(int n, vector<vector<int>>& edgeList, vector<vector<int>>& queries) {
        vector<int> parent(n);
        iota(parent.begin(), parent.end(), 0);
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<vector<int>> edges = edgeList;
        sort(edges.begin(), edges.end(), [](const vector<int>& a, const vector<int>& b) { return a[2] < b[2]; });
        // Query numbers, smallest limit first. The numbers say where each answer belongs.
        vector<int> order(queries.size());
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) { return queries[x][2] < queries[y][2]; });
        vector<bool> answer(queries.size(), false);
        size_t k = 0;
        for (int qi : order) {
            int p = queries[qi][0], q = queries[qi][1], limit = queries[qi][2];
            // Edges joined for smaller limits stay joined, so k never moves back.
            while (k < edges.size() && edges[k][2] < limit) {
                int u = edges[k][0], v = edges[k][1];
                int rootU = root(u), rootV = root(v);
                parent[rootU] = rootV;
                k++;
            }
            int rootP = root(p), rootQ = root(q);
            answer[qi] = rootP == rootQ;
        }
        return answer;
    }
};
