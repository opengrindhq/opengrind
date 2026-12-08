#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructCompleteTree(vector<int>& values) {
        int n = values.size();
        vector<TreeNode*> nodes(n);
        for (int i = 0; i < n; i++) nodes[i] = new TreeNode(values[i]);
        for (int i = 0; i < n; i++) {
            if (2 * i + 1 < n) nodes[i]->left = nodes[2 * i + 1];
            if (2 * i + 2 < n) nodes[i]->right = nodes[2 * i + 2];
        }
        return nodes[0];
    }
};
