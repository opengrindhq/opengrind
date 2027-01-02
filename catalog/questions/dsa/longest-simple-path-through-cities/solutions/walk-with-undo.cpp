#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestRoute(int cities, vector<vector<int>>& routes, int start, int goal) {
        vector<vector<int>> graph(cities);
        for (auto& r : routes) graph[r[0]].push_back(r[1]);
        vector<bool> onPath(cities, false);
        int best = 0;
        walk(graph, onPath, start, goal, 1, best);
        return best;
    }

private:
    void walk(const vector<vector<int>>& graph, vector<bool>& onPath, int city, int goal, int count, int& best) {
        if (city == goal) {
            best = max(best, count);
            return;
        }
        onPath[city] = true;
        for (int nextCity : graph[city]) {
            if (!onPath[nextCity]) walk(graph, onPath, nextCity, goal, count + 1, best);
        }
        onPath[city] = false;
    }
};
