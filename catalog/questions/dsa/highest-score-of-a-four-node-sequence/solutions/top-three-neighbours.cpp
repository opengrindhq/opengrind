#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& scores, vector<vector<int>>& edges) {
        int n = scores.size();
        vector<vector<int>> neighbours(n);
        for (auto& e : edges) {
            neighbours[e[0]].push_back(e[1]);
            neighbours[e[1]].push_back(e[0]);
        }
        // Keep the three best-scoring neighbours of each node.
        vector<vector<int>> best(n);
        for (int v = 0; v < n; ++v) {
            vector<int> ns = neighbours[v];
            int keep = min(3, (int)ns.size());
            partial_sort(ns.begin(), ns.begin() + keep, ns.end(),
                         [&](int p, int q) { return scores[p] > scores[q]; });
            best[v].assign(ns.begin(), ns.begin() + keep);
        }
        int answer = -1;
        for (auto& e : edges) {
            for (int dir = 0; dir < 2; ++dir) {
                int u = dir == 0 ? e[0] : e[1];
                int v = dir == 0 ? e[1] : e[0];
                for (int x : best[u]) {
                    if (x == v) continue;
                    for (int y : best[v]) {
                        if (y == u || y == x) continue;
                        answer = max(answer, scores[x] + scores[u] + scores[v] + scores[y]);
                    }
                }
            }
        }
        return answer;
    }
};
