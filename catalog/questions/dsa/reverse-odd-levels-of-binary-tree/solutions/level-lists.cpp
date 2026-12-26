#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* reverseOddLevels(TreeNode* root) {
        vector<TreeNode*> nodes;
        if (root != nullptr) nodes.push_back(root);
        int level = 0;
        while (!nodes.empty()) {
            bool odd = level % 2 == 1;
            vector<int> values;
            for (TreeNode* node : nodes) values.push_back(node->val);
            vector<int> newValues = values;
            if (odd) reverse(newValues.begin(), newValues.end());
            for (size_t i = 0; i < nodes.size(); i++) nodes[i]->val = newValues[i];
            // Values move, nodes don't, so the children still come out left to right.
            vector<TreeNode*> nextNodes;
            for (TreeNode* node : nodes) {
                if (node->left != nullptr) {
                    nextNodes.push_back(node->left);
                    nextNodes.push_back(node->right);
                }
            }
            nodes = nextNodes;
            level++;
        }
        return root;
    }
};
