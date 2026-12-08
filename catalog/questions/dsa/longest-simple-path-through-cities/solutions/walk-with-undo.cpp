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
        search(graph, onPath, start, goal, 1, best);
        return best;
    }

private:
    void search(const vector<vector<int>>& graph, vector<bool>& onPath, int city, int goal, int count, int& best) {
        if (city == goal) {
            best = max(best, count);
            return;
        }
        onPath[city] = true;
        for (int next : graph[city]) {
            if (!onPath[next]) search(graph, onPath, next, goal, count + 1, best);
        }
        onPath[city] = false;
    }
};
