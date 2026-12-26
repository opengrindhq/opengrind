#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestRoute(int n, vector<vector<int>>& edges) {
        const long long INF = LLONG_MAX;
        vector<int> cameFrom(n + 1, 0);
        vector<long long> best(n + 1, INF);
        best[1] = 0;
        for (int pass = 0; pass < n - 1; pass++) {
            for (auto& road : edges) {
                int a = road[0], b = road[1], w = road[2];
                for (auto [u, v] : {pair{a, b}, pair{b, a}}) {
                    if (best[u] != INF && best[u] + w < best[v]) {
                        cameFrom[v] = u;
                        best[v] = best[u] + w;
                    }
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
