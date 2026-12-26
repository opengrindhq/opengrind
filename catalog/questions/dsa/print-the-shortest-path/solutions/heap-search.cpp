#include <algorithm>
#include <climits>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestRoute(int n, vector<vector<int>>& edges) {
        vector<vector<pair<int, int>>> graph(n + 1);
        for (auto& road : edges) {
            graph[road[0]].push_back({road[1], road[2]});
            graph[road[1]].push_back({road[0], road[2]});
        }
        const long long INF = LLONG_MAX;
        vector<long long> best(n + 1, INF);
        vector<int> cameFrom(n + 1, 0);
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<>> heap;
        best[1] = 0;
        heap.push({0, 1});
        while (!heap.empty()) {
            auto [dist, town] = heap.top();
            heap.pop();
            if (dist > best[town]) continue;
            for (auto [nxt, w] : graph[town]) {
                long long arrival = dist + w;
                if (arrival < best[nxt]) {
                    best[nxt] = arrival;
                    cameFrom[nxt] = town;
                    heap.push({arrival, nxt});
                }
            }
        }
        if (best[n] == INF) return {-1};
        vector<int> route = {n};
        while (route.back() != 1) route.push_back(cameFrom[route.back()]);
        reverse(route.begin(), route.end());
        vector<int> answer = {(int)best[n]};
        answer.insert(answer.end(), route.begin(), route.end());
        return answer;
    }
};
