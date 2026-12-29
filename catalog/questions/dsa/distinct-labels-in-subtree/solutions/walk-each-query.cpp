#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctInSubtrees(vector<int>& parent, vector<int>& labels, vector<int>& queries) {
        int n = parent.size();
        vector<vector<int>> children(n);
        for (int v = 1; v < n; v++) children[parent[v]].push_back(v);
        vector<int> answers;
        for (int u : queries) {
            vector<int> subtree = {u};  // the nodes found so far; it grows as we walk it
            unordered_set<int> seen;
            for (int i = 0; i < (int)subtree.size(); i++) {
                int v = subtree[i];
                seen.insert(labels[v]);
                for (int c : children[v]) subtree.push_back(c);
            }
            answers.push_back(seen.size());
        }
        return answers;
    }
};
