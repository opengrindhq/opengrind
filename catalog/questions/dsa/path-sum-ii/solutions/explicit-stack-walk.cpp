#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> pathSum(TreeNode* root, int targetSum) {
        vector<vector<int>> answers;
        vector<int> path;
        int total = 0;
        // Each entry is (node, true) on the way in and (node, false) on the way out.
        vector<pair<TreeNode*, bool>> pending;
        if (root != nullptr) pending.push_back({root, true});
        while (!pending.empty()) {
            pair<TreeNode*, bool> top = pending.back();
            pending.pop_back();
            TreeNode* node = top.first;
            if (!top.second) {
                total -= node->val;
                path.pop_back();
                continue;
            }
            total += node->val;
            path.push_back(node->val);
            if (node->left == nullptr && node->right == nullptr && total == targetSum) {
                answers.push_back(path);
            }
            pending.push_back({node, false});
            if (node->right != nullptr) pending.push_back({node->right, true});
            if (node->left != nullptr) pending.push_back({node->left, true});
        }
        return answers;
    }
};
