#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nodesWithoutSiblings(TreeNode* root) {
        if (root == nullptr) return {};
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            if (node->left != nullptr) stack.push_back(node->left);
            if (node->right != nullptr) stack.push_back(node->right);
        }
        vector<int> result;
        long long looks = 0;  // how many nodes all the searches looked at
        for (TreeNode* node : nodes) {
            if (node == root) continue;
            for (TreeNode* parent : nodes) {
                looks++;
                if (parent->left == node || parent->right == node) {
                    if (parent->left == nullptr || parent->right == nullptr) result.push_back(node->val);
                    break;
                }
            }
        }
        return result;
    }
};
