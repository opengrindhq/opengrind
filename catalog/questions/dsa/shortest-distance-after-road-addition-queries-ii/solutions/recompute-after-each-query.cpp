#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistanceAfterQueries(int n, vector<vector<int>>& queries) {
        // into[city] lists the cities that have a new road ending at that city.
        vector<vector<int>> into(n);
        vector<int> answer;
        for (auto& q : queries) {
            int u = q[0], v = q[1];
            into[v].push_back(u);
            vector<int> dist(n, 0);
            for (int city = 1; city < n; city++) {
                int best = dist[city - 1] + 1;
                for (int start : into[city]) {
                    best = min(best, dist[start] + 1);
                }
                dist[city] = best;
            }
            answer.push_back(dist[n - 1]);
        }
        return answer;
    }
};
