#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* binaryTreeToBst(TreeNode* root) {
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        while (!stack.empty() || node) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            node = node->right;
        }
        vector<int> values;
        for (TreeNode* n : nodes) values.push_back(n->val);
        sort(values.begin(), values.end());
        for (size_t i = 0; i < nodes.size(); i++) nodes[i]->val = values[i];
        return root;
    }
};
