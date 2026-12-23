#include <algorithm>
#include <queue>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> pathToNode(vector<int>& levels, int x) {
        unordered_map<int, int> parent;
        parent[levels[0]] = -1;  // the root has no parent
        queue<int> q;
        q.push(levels[0]);
        size_t idx = 1;
        while (!q.empty()) {
            int node = q.front();
            q.pop();
            int left = levels[idx];  // the next unread pair is this node's
            int right = levels[idx + 1];
            for (int child : {left, right}) {
                if (child != -1) {
                    parent[child] = node;
                    q.push(child);
                }
            }
            idx += 2;
        }
        vector<int> path;
        for (int current = x; current != -1; current = parent[current]) {
            path.push_back(current);
        }
        reverse(path.begin(), path.end());  // collected from x up, wanted from the root down
        return path;
    }
};
