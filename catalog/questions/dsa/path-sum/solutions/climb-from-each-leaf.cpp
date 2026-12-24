#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool hasPathSum(TreeNode* root, int targetSum) {
        if (root == nullptr) {
            return false;
        }
        // One walk notes each node's parent and collects the leaves.
        unordered_map<TreeNode*, TreeNode*> parent = {{root, nullptr}};
        vector<TreeNode*> leaves;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            if (node->left == nullptr && node->right == nullptr) {
                leaves.push_back(node);
            }
            for (TreeNode* child : {node->left, node->right}) {
                if (child != nullptr) {
                    parent[child] = node;
                    stack.push_back(child);
                }
            }
        }
        for (TreeNode* leaf : leaves) {
            int total = 0;
            TreeNode* current = leaf;
            while (current != nullptr) {
                int value = current->val;
                total += value;
                current = parent[current];
            }
            if (total == targetSum) {
                return true;
            }
        }
        return false;
    }
};
