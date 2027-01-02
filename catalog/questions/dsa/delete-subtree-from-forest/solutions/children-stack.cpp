#include <vector>
using namespace std;

class Solution {
public:
    vector<int> deleteSubtree(vector<int>& parents, int target) {
        int n = parents.size();
        vector<vector<int>> children(n);
        for (int i = 0; i < n; i++) {
            int parent = parents[i];
            if (parent != -1) children[parent].push_back(i);
        }
        vector<bool> removed(n, false);
        vector<int> stack = {target};
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            removed[node] = true;
            vector<int>& below = children[node];
            for (int child : below) stack.push_back(child);
        }
        vector<int> kept;
        for (int i = 0; i < n; i++) {
            if (!removed[i]) kept.push_back(i);
        }
        return kept;
    }
};
