#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSubTrees(int n, vector<vector<int>>& edges, string labels) {
        vector<vector<int>> neighbours(n);
        for (auto& edge : edges) {
            neighbours[edge[0]].push_back(edge[1]);
            neighbours[edge[1]].push_back(edge[0]);
        }

        vector<int> parent(n, -1);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            for (int next : neighbours[node]) {
                if (!seen[next]) {
                    seen[next] = true;
                    parent[next] = node;
                    stack.push_back(next);
                }
            }
        }

        vector<int> answer(n, 0);
        for (int root = 0; root < n; root++) {
            // List the subtree by walking down from its root, never back up through a parent.
            vector<int> subtree = {root};
            int count = 0;
            for (size_t i = 0; i < subtree.size(); i++) {
                int node = subtree[i];
                if (labels[node] == labels[root]) {
                    count++;
                }
                for (int next : neighbours[node]) {
                    if (next != parent[node]) {
                        subtree.push_back(next);
                    }
                }
            }
            answer[root] = count;
        }
        return answer;
    }
};
