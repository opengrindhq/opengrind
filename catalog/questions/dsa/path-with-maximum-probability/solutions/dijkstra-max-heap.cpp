#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    double maxProbability(int n, vector<vector<int>>& edges, vector<double>& succProb, int startNode, int endNode) {
        vector<vector<pair<int, double>>> graph(n);
        for (size_t i = 0; i < edges.size(); i++) {
            graph[edges[i][0]].push_back({edges[i][1], succProb[i]});
            graph[edges[i][1]].push_back({edges[i][0], succProb[i]});
        }
        vector<double> best(n, 0.0);
        best[startNode] = 1.0;
        priority_queue<pair<double, int>> heap;
        heap.push({1.0, startNode});
        while (!heap.empty()) {
            auto top = heap.top();
            heap.pop();
            double chance = top.first;
            int node = top.second;
            if (node == endNode) return chance;
            if (chance < best[node]) continue;
            for (auto& edge : graph[node]) {
                double candidate = chance * edge.second;
                if (candidate > best[edge.first]) {
                    best[edge.first] = candidate;
                    heap.push({candidate, edge.first});
                }
            }
        }
        return 0.0;
    }
};
