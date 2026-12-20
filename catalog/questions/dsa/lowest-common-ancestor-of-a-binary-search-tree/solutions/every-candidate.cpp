#include <utility>
#include <vector>
using namespace std;

class Solution {
    bool holds(TreeNode* top, TreeNode* target) {
        vector<TreeNode*> waiting = {top};
        while (!waiting.empty()) {
            TreeNode* cur = waiting.back();
            waiting.pop_back();
            if (cur == target) return true;
            if (cur->left != nullptr) waiting.push_back(cur->left);
            if (cur->right != nullptr) waiting.push_back(cur->right);
        }
        return false;
    }

public:
    TreeNode* lowestCommonAncestor(TreeNode* root, TreeNode* p, TreeNode* q) {
        vector<pair<int, TreeNode*>> nodes;
        vector<pair<TreeNode*, int>> stack = {{root, 0}};
        while (!stack.empty()) {
            auto [node, depth] = stack.back();
            stack.pop_back();
            nodes.push_back({depth, node});
            if (node->left != nullptr) stack.push_back({node->left, depth + 1});
            if (node->right != nullptr) stack.push_back({node->right, depth + 1});
        }

        TreeNode* best = nullptr;
        int deepest = -1;
        for (auto [depth, node] : nodes) {
            bool deeper = depth > deepest;  // only a deeper node can beat the best so far
            bool found = deeper && holds(node, p);  // p is in this node's subtree
            bool both = found && holds(node, q);  // and so is q
            if (both) {
                best = node;
                deepest = depth;
            }
        }
        return best;
    }
};
