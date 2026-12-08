#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathToNode(vector<int>& levels, int x) {
        unordered_map<int, int> parent;
        parent[levels[0]] = -1;
        queue<int> q;
        q.push(levels[0]);
        size_t idx = 1;
        while (!q.empty()) {
            int node = q.front();
            q.pop();
            for (int k = 0; k < 2; k++) {
                int child = levels[idx + k];
                if (child != -1) {
                    parent[child] = node;
                    q.push(child);
                }
            }
            idx += 2;
        }
        vector<int> path;
        for (int node = x; node != -1; node = parent[node]) {
            path.push_back(node);
        }
        reverse(path.begin(), path.end());
        return path;
    }
};
