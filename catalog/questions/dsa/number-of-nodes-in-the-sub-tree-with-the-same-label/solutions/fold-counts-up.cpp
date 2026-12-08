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
        vector<int> order;
        seen[0] = true;
        vector<int> stack = {0};
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            order.push_back(node);
            for (int next : neighbours[node]) {
                if (!seen[next]) {
                    seen[next] = true;
                    parent[next] = node;
                    stack.push_back(next);
                }
            }
        }

        vector<vector<int>> counts(n, vector<int>(26, 0));
        vector<int> answer(n, 0);
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            int node = order[i];
            int letter = labels[node] - 'a';
            counts[node][letter] += 1;
            answer[node] = counts[node][letter];
            if (parent[node] != -1) {
                for (int c = 0; c < 26; c++) {
                    counts[parent[node]][c] += counts[node][c];
                }
            }
        }
        return answer;
    }
};
