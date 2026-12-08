#include <vector>
using namespace std;

class Solution {
public:
    vector<int> deleteSubtree(vector<int>& parents, int target) {
        int n = parents.size();
        vector<vector<int>> children(n);
        for (int i = 0; i < n; i++) {
            if (parents[i] != -1) children[parents[i]].push_back(i);
        }
        vector<bool> removed(n, false);
        vector<int> stack = {target};
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            removed[node] = true;
            for (int c : children[node]) stack.push_back(c);
        }
        vector<int> kept;
        for (int i = 0; i < n; i++) {
            if (!removed[i]) kept.push_back(i);
        }
        return kept;
    }
};
