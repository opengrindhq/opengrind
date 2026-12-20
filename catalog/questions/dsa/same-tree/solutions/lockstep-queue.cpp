#include <queue>
#include <utility>

class Solution {
public:
    bool isSameTree(TreeNode* p, TreeNode* q) {
        // Each entry is a pair of places: a node of p and the node in the same place in q.
        std::queue<std::pair<TreeNode*, TreeNode*>> queue;
        queue.push({p, q});
        while (!queue.empty()) {
            TreeNode* a = queue.front().first;
            TreeNode* b = queue.front().second;
            queue.pop();
            if (a == nullptr && b == nullptr) {
                continue;
            }
            if (a == nullptr || b == nullptr || a->val != b->val) {
                return false;
            }
            queue.push({a->left, b->left});
            queue.push({a->right, b->right});
        }
        return true;
    }
};
