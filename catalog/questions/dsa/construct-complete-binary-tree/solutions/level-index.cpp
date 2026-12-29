#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructCompleteTree(vector<int>& values) {
        int n = values.size();
        vector<TreeNode*> nodes(n);
        for (int i = 0; i < n; i++) nodes[i] = new TreeNode(values[i]);
        for (int i = 0; i < n; i++) {
            int left = 2 * i + 1;  // position i's children, when those positions exist
            int right = 2 * i + 2;
            if (left < n) nodes[i]->left = nodes[left];
            if (right < n) nodes[i]->right = nodes[right];
        }
        return nodes[0];
    }
};
