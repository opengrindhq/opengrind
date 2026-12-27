#include <unordered_map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* sufficientSubset(TreeNode* root, int limit) {
        if (root == nullptr) return nullptr;
        // Each node with the total of its path from the root. A parent is always listed before its children.
        vector<pair<TreeNode*, long long>> order;
        vector<pair<TreeNode*, long long>> stack;
        stack.push_back(make_pair(root, (long long)root->val));
        while (!stack.empty()) {
            pair<TreeNode*, long long> top = stack.back();
            stack.pop_back();
            order.push_back(top);
            TreeNode* node = top.first;
            long long total = top.second;
            if (node->left != nullptr) stack.push_back(make_pair(node->left, total + node->left->val));
            if (node->right != nullptr) stack.push_back(make_pair(node->right, total + node->right->val));
        }
        unordered_map<TreeNode*, bool> alive;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            TreeNode* node = order[i].first;
            long long total = order[i].second;
            bool keep;
            if (node->left == nullptr && node->right == nullptr) {
                keep = total >= limit;
            } else {
                if (node->left != nullptr && !alive[node->left]) node->left = nullptr;
                if (node->right != nullptr && !alive[node->right]) node->right = nullptr;
                keep = node->left != nullptr || node->right != nullptr;
            }
            alive[node] = keep;
        }
        return alive[root] ? root : nullptr;
    }
};
