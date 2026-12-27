#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> friendsOfFriends(int users, vector<int>& left, vector<int>& right, int source) {
        vector<vector<int>> adj(users);
        for (size_t i = 0; i < left.size(); i++) {
            adj[left[i]].push_back(right[i]);
            adj[right[i]].push_back(left[i]);
        }
        vector<int> dist(users, -1);
        dist[source] = 0;
        queue<int> q;
        q.push(source);
        while (!q.empty()) {
            int u = q.front();
            q.pop();
            for (int v : adj[u]) {
                if (dist[v] == -1) {
                    dist[v] = dist[u] + 1;
                    q.push(v);
                }
            }
        }
        vector<int> result;
        for (int user = 0; user < users; user++) {
            if (dist[user] == 2) result.push_back(user);
        }
        return result;
    }
};
