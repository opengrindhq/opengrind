#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAtDistance(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto& qr : queries) {
            int s = qr[0], t = qr[1];
            vector<int> dist(n + 1, -1);
            dist[s] = 0;
            for (int d = 0; d < t; d++) {
                int far = d + 1;
                for (auto& e : edges) {
                    int u = e[0], v = e[1];
                    if (dist[u] == d && dist[v] < 0) {
                        dist[v] = far;
                    } else if (dist[v] == d && dist[u] < 0) {
                        dist[u] = far;
                    }
                }
            }
            int count = 0;
            for (int i = 1; i <= n; i++) {
                if (dist[i] == t) count++;
            }
            answers.push_back(count);
        }
        return answers;
    }
};
