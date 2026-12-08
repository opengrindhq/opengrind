#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> replaceWithDepth(vector<int>& nodes) {
        vector<int> out = nodes;
        queue<pair<int, int>> q;
        q.push({0, 0});
        int next = 1;
        while (!q.empty()) {
            pair<int, int> cur = q.front();
            q.pop();
            out[cur.first] = cur.second;
            for (int s = 0; s < 2; s++) {
                if (next < (int)nodes.size() && nodes[next] != -1) {
                    q.push({next, cur.second + 1});
                }
                next++;
            }
        }
        return out;
    }
};
