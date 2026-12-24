#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minReorder(int n, vector<vector<int>>& connections) {
        vector<vector<pair<int, int>>> neighbours(n);
        for (auto& road : connections) {
            neighbours[road[0]].push_back({road[1], 1});
            neighbours[road[1]].push_back({road[0], 0});
        }
        vector<bool> seen(n, false);
        seen[0] = true;
        queue<int> pending;
        pending.push(0);
        int changes = 0;
        while (!pending.empty()) {
            int city = pending.front();
            pending.pop();
            for (auto& [nxt, cost] : neighbours[city]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    changes += cost;
                    pending.push(nxt);
                }
            }
        }
        return changes;
    }
};
