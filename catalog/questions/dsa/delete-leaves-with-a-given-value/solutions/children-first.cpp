#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* removeLeafNodes(TreeNode* root, int target) {
        if (!root) return nullptr;
        // Each node comes before its descendants in this list, so walking it backwards judges children first.
        vector<TreeNode*> order;
        vector<TreeNode*> stack{root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            order.push_back(node);
            if (node->left) stack.push_back(node->left);
            if (node->right) stack.push_back(node->right);
        }
        unordered_set<TreeNode*> gone;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i];
            if (node->left && gone.count(node->left)) node->left = nullptr;
            if (node->right && gone.count(node->right)) node->right = nullptr;
            if (!node->left && !node->right && node->val == target) gone.insert(node);
        }
        return gone.count(root) ? nullptr : root;
    }
};
