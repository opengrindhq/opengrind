#include <set>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int distinctLettersOnPaths(int n, string letters, vector<vector<int>>& edges, vector<vector<int>>& ops) {
        const long long MOD = 1000000007LL;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        string names = letters;
        long long total = 0, power = 1;
        for (auto& op : ops) {
            int a = op[1], b = op[2];
            if (op[0] == 1) {
                names[a] = (char)('a' + b);
                continue;
            }
            vector<int> parent(n, -1);
            parent[a] = a;
            vector<int> queue = {a};
            for (size_t i = 0; i < queue.size(); ++i) {
                int x = queue[i];
                for (int w : adj[x]) {
                    if (parent[w] == -1) {
                        parent[w] = x;
                        queue.push_back(w);
                    }
                }
            }
            int x = b;
            vector<int> path = {x};
            while (x != a) {
                x = parent[x];
                path.push_back(x);
            }
            set<char> found;
            for (int node : path) found.insert(names[node]);
            long long count = (long long)found.size();
            power = power * 3 % MOD;
            total = (total + count * power) % MOD;
        }
        return (int)total;
    }
};
