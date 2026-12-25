#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* binaryTreeToBst(TreeNode* root) {
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack;
        TreeNode* node = root;
        int count = 0;
        while (!stack.empty() || node) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            count = (int)nodes.size();
            node = node->right;
        }
        vector<int> values;
        for (TreeNode* n : nodes) {
            int taken = n->val;
            values.push_back(taken);
            int i = (int)values.size() - 1;
            while (i > 0 && values[i - 1] > taken) {
                values[i] = values[i - 1];
                i--;
            }
            values[i] = taken;
        }
        for (int k = 0; k < count; k++) nodes[k]->val = values[k];
        return root;
    }
};
