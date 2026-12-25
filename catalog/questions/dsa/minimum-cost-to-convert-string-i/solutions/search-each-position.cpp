#include <functional>
#include <queue>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string source, string target, vector<char>& original, vector<char>& changed,
                          vector<int>& cost) {
        const long long INF = 1LL << 60;
        vector<vector<pair<int, int>>> adj(26);
        for (size_t c = 0; c < original.size(); c++) adj[original[c] - 'a'].push_back({changed[c] - 'a', cost[c]});
        long long total = 0;
        // Each position gets its own search, so the same letter is searched from again for every repeat.
        for (size_t p = 0; p < source.size(); p++) {
            int start = source[p] - 'a', goal = target[p] - 'a';
            // dist[letter] is the cheapest way known to turn the start letter into that letter.
            vector<long long> dist(26, INF);
            dist[start] = 0;
            priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<>> heap;
            heap.push({0, start});
            while (!heap.empty()) {
                auto [d, u] = heap.top();
                heap.pop();
                if (d > dist[u]) continue;
                for (auto [v, z] : adj[u]) {
                    if (d + z < dist[v]) {
                        dist[v] = d + z;
                        heap.push({dist[v], v});
                    }
                }
            }
            long long price = dist[goal];
            if (price >= INF) return -1;
            total += price;
        }
        return total;
    }
};
