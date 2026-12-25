#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistanceAfterQueries(int n, vector<vector<int>>& queries) {
        const int unreachable = n;  // more than any real distance
        vector<vector<int>> roadsFrom(n);
        for (int i = 0; i + 1 < n; i++) {
            roadsFrom[i].push_back(i + 1);
        }
        vector<int> answer;
        for (auto& query : queries) {
            int u = query[0], v = query[1];
            roadsFrom[u].push_back(v);
            vector<int> dist(n, unreachable);
            dist[0] = 0;
            for (int city = 0; city < n - 1; city++) {
                // Every road into this city starts at a lower number, so dist[city] is final.
                for (int target : roadsFrom[city]) {
                    int steps = dist[city] + 1;
                    if (steps < dist[target]) {
                        dist[target] = steps;
                    }
                }
            }
            answer.push_back(dist[n - 1]);
        }
        return answer;
    }
};
