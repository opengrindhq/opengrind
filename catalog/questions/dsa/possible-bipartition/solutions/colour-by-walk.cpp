#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    bool possibleBipartition(int n, vector<vector<int>>& dislikes) {
        vector<vector<int>> graph(n + 1);
        for (const auto& pair : dislikes) {
            graph[pair[0]].push_back(pair[1]);
            graph[pair[1]].push_back(pair[0]);
        }
        vector<int> colour(n + 1, -1);
        for (int start = 1; start <= n; start++) {
            if (colour[start] != -1) {
                continue;
            }
            colour[start] = 0;
            queue<int> q;
            q.push(start);
            while (!q.empty()) {
                int person = q.front();
                q.pop();
                for (int other : graph[person]) {
                    if (colour[other] == -1) {
                        colour[other] = 1 - colour[person];
                        q.push(other);
                    } else if (colour[other] == colour[person]) {
                        return false;
                    }
                }
            }
        }
        return true;
    }
};
