#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitEvenly(TreeNode* root) {
        // Gather every node, and the whole tree's sum.
        vector<TreeNode*> nodes;
        long long whole = 0;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            whole += node->val;
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        // Cut above each node other than the root: walk the piece below the cut and add it up.
        for (size_t i = 1; i < nodes.size(); i++) {
            long long below = 0;
            stack.push_back(nodes[i]);
            while (!stack.empty()) {
                TreeNode* current = stack.back();
                stack.pop_back();
                below += current->val;
                if (current->left) stack.push_back(current->left);
                if (current->right) stack.push_back(current->right);
            }
            long long rest = whole - below;
            if (below == rest) return true;
        }
        return false;
    }
};
