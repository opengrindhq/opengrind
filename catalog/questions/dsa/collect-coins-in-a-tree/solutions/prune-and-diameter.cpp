#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int collectCoins(vector<int>& coins, vector<vector<int>>& edges) {
        int n = coins.size();
        if (find(coins.begin(), coins.end(), 1) == coins.end()) return 0;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> links(n);
        for (int node = 0; node < n; node++) links[node] = adj[node].size();
        vector<bool> kept(n, true);
        vector<int> stack;
        for (int node = 0; node < n; node++) {
            if (links[node] == 1 && coins[node] == 0) stack.push_back(node);
        }
        while (!stack.empty()) {
            int leaf = stack.back();
            stack.pop_back();
            kept[leaf] = false;
            for (int near : adj[leaf]) {
                if (kept[near]) {
                    links[near]--;
                    if (links[near] == 1 && coins[near] == 0) stack.push_back(near);
                }
            }
        }
        // What is left is the smallest connected part that holds every coin.
        int edgesLeft = count(kept.begin(), kept.end(), true) - 1;
        auto farthest = [&](int start) -> pair<int, int> {
            vector<int> dist(n, -1);
            dist[start] = 0;
            queue<int> queue;
            queue.push(start);
            int far = start;
            while (!queue.empty()) {
                int node = queue.front();
                queue.pop();
                far = node;  // nearest nodes come first, so the last one taken is a farthest
                for (int near : adj[node]) {
                    if (kept[near] && dist[near] < 0) {
                        dist[near] = dist[node] + 1;
                        queue.push(near);
                    }
                }
            }
            return {far, dist[far]};
        };
        int first = find(kept.begin(), kept.end(), true) - kept.begin();
        int end = farthest(first).first;
        int diameter = farthest(end).second;
        return 2 * edgesLeft - diameter;
    }
};
