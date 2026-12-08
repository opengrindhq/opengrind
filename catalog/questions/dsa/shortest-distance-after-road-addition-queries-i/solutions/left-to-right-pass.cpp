#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistanceAfterQueries(int n, vector<vector<int>>& queries) {
        vector<vector<int>> roadsFrom(n);
        for (int i = 0; i + 1 < n; i++) {
            roadsFrom[i].push_back(i + 1);
        }
        vector<int> answer;
        for (auto& query : queries) {
            roadsFrom[query[0]].push_back(query[1]);
            vector<int> dist(n, n);
            dist[0] = 0;
            for (int city = 0; city < n - 1; city++) {
                for (int next : roadsFrom[city]) {
                    dist[next] = min(dist[next], dist[city] + 1);
                }
            }
            answer.push_back(dist[n - 1]);
        }
        return answer;
    }
};
