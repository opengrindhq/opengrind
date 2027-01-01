#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countVisitedNodes(vector<int>& edges) {
        int n = edges.size();
        vector<int> answer(n, 0);
        vector<int> state(n, 0);  // 0 unseen, 1 on the current walk, 2 finished
        vector<int> path;
        for (int start = 0; start < n; start++) {
            if (state[start] != 0) continue;
            path.clear();
            int node = start;
            while (state[node] == 0) {
                state[node] = 1;
                path.push_back(node);
                node = edges[node];
            }
            int end = path.size();
            if (state[node] == 1) {
                int idx = find(path.begin(), path.end(), node) - path.begin();
                int loop = path.size() - idx;
                for (int k = idx; k < (int)path.size(); k++) {
                    answer[path[k]] = loop;
                    state[path[k]] = 2;
                }
                end = idx;
            }
            for (int k = end - 1; k >= 0; k--) {
                int v = path[k];
                int after = edges[v];
                answer[v] = answer[after] + 1;
                state[v] = 2;
            }
        }
        return answer;
    }
};
