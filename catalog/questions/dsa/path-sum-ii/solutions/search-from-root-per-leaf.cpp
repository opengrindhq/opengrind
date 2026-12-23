#include <numeric>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pathSum(TreeNode* root, int targetSum) {
        if (root == nullptr) return {};
        vector<TreeNode*> leaves;
        vector<TreeNode*> pending = {root};
        while (!pending.empty()) {
            TreeNode* node = pending.back();
            pending.pop_back();
            if (node->left == nullptr && node->right == nullptr) leaves.push_back(node);
            for (TreeNode* child : {node->left, node->right}) {
                if (child != nullptr) pending.push_back(child);
            }
        }
        vector<vector<int>> answers;
        for (TreeNode* leaf : leaves) {
            vector<int> path = findPath(root, leaf);
            int total = accumulate(path.begin(), path.end(), 0);
            if (total == targetSum) answers.push_back(path);
        }
        return answers;
    }

private:
    // Search from the root until the target node is reached, and return the values on the way.
    vector<int> findPath(TreeNode* root, TreeNode* target) {
        vector<pair<TreeNode*, vector<int>>> pending;
        pending.push_back({root, {root->val}});
        while (!pending.empty()) {
            auto [node, path] = pending.back();
            pending.pop_back();
            if (node == target) return path;
            if (node->right != nullptr) {
                vector<int> longer = path;
                longer.push_back(node->right->val);
                pending.push_back({node->right, longer});
            }
            if (node->left != nullptr) {
                vector<int> longer = path;
                longer.push_back(node->left->val);
                pending.push_back({node->left, longer});
            }
        }
        return {};
    }
};
