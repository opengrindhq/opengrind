#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findRoot(int n, vector<vector<int>>& edges) {
        vector<vector<int>> links(n);
        for (auto& e : edges) {
            int a = e[0], b = e[1];
            links[a].push_back(b);
            links[b].push_back(a);
        }
        for (int root = 0; root < n; root++) {
            vector<int> parent(n, -1), children(n, 0);
            int most = 0;
            vector<int> order = {root};
            for (int i = 0; i < (int)order.size(); i++) {
                int node = order[i];
                vector<int> kids;
                for (int other : links[node]) {
                    if (other != parent[node]) kids.push_back(other);
                }
                children[node] = (int)kids.size();
                most = max(most, children[node]);
                for (int kid : kids) {
                    parent[kid] = node;
                    order.push_back(kid);
                }
            }
            if (most <= 2) return root;
        }
        return -1;
    }
};
