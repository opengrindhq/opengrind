#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minimumTime(int n, vector<vector<int>>& edges, vector<int>& disappear) {
        vector<vector<pair<int, int>>> graph(n);
        for (auto& edge : edges) {
            graph[edge[0]].push_back({edge[1], edge[2]});
            graph[edge[1]].push_back({edge[0], edge[2]});
        }
        const long long unreached = 1LL << 62;
        vector<long long> arrival(n, unreached);
        arrival[0] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push({0, 0});
        while (!heap.empty()) {
            auto [time, u] = heap.top();
            heap.pop();
            if (time != arrival[u]) {
                continue;
            }
            for (auto [v, length] : graph[u]) {
                long long t = time + length;
                // Arriving at v is valid only strictly before v vanishes.
                if (t < disappear[v] && t < arrival[v]) {
                    arrival[v] = t;
                    heap.push({t, v});
                }
            }
        }
        vector<int> answer(n);
        for (int i = 0; i < n; i++) {
            answer[i] = arrival[i] < unreached ? (int)arrival[i] : -1;
        }
        return answer;
    }
};
