#include <algorithm>
#include <climits>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minScore(int n, vector<vector<int>>& roads) {
        vector<vector<pair<int, int>>> adjacent(n + 1);
        for (auto& road : roads) {
            adjacent[road[0]].push_back({road[1], road[2]});
            adjacent[road[1]].push_back({road[0], road[2]});
        }

        vector<bool> seen(n + 1, false);
        seen[1] = true;
        queue<int> pending;
        pending.push(1);
        int shortest = INT_MAX;
        while (!pending.empty()) {
            int city = pending.front();
            pending.pop();
            for (auto& edge : adjacent[city]) {
                // A route may reuse roads, so every road the walk touches counts.
                shortest = min(shortest, edge.second);
                if (!seen[edge.first]) {
                    seen[edge.first] = true;
                    pending.push(edge.first);
                }
            }
        }
        return shortest;
    }
};
