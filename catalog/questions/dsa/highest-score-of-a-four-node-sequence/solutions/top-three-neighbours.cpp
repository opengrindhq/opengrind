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
        // Best score first, then keep three: two other nodes can rule out at most two of them.
        vector<vector<int>> best(n);
        for (int v = 0; v < n; ++v) {
            vector<int>& ns = neighbours[v];
            sort(ns.begin(), ns.end(), [&](int p, int q) { return scores[p] > scores[q]; });
            best[v].assign(ns.begin(), ns.begin() + min(3, (int)ns.size()));
        }
        int answer = -1;
        for (auto& e : edges) {
            int a = e[0], b = e[1];
            // The best sequence with a and b in the middle.
            int here = -1;
            vector<int> path;
            for (auto [u, v] : {pair{a, b}, pair{b, a}}) {
                // u and v are the middle pair: x is next to u, y is next to v.
                for (int x : best[u]) {
                    if (x == v) continue;
                    for (int y : best[v]) {
                        if (y == u || y == x) continue;
                        int total = scores[x] + scores[u] + scores[v] + scores[y];
                        if (total > here) {
                            here = total;
                            path = {x, u, v, y};
                        }
                    }
                }
            }
            answer = max(answer, here);
        }
        return answer;
    }
};
