#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxWeight(int n, vector<vector<int>>& edges, int threshold) {
        const int INF = 1000000000;
        vector<vector<pair<int, int>>> reverse(n);
        for (auto& e : edges) reverse[e[1]].push_back({e[0], e[2]});
        vector<int> best(n, INF);
        best[0] = 0;
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        heap.push({0, 0});
        while (!heap.empty()) {
            int cost = heap.top().first, node = heap.top().second;
            heap.pop();
            if (cost > best[node]) continue;
            for (auto& edge : reverse[node]) {
                int prev = edge.first, w = edge.second;
                int cand = max(cost, w);
                if (cand < best[prev]) {
                    best[prev] = cand;
                    heap.push({cand, prev});
                }
            }
        }
        int worst = *max_element(best.begin(), best.end());
        return worst == INF ? -1 : worst;
    }
};
