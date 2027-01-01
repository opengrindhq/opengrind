#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int deepestRightLeaf(TreeNode* tree) {
        int best = -1;
        for (int depth = 0;; depth++) {
            vector<TreeNode*> reached;
            vector<tuple<TreeNode*, int, bool>> stack;
            stack.push_back(make_tuple(tree, 0, false));
            while (!stack.empty()) {
                auto [node, d, isRight] = stack.back();
                stack.pop_back();
                if (d == depth) {
                    reached.push_back(node);
                    // Every walk goes one level deeper, left to right, so a right leaf found now beats the one before it.
                    if (isRight && node->left == nullptr && node->right == nullptr) best = node->val;
                } else {
                    // The right child goes on first, so the left one comes off first.
                    if (node->right != nullptr) stack.push_back(make_tuple(node->right, d + 1, true));
                    if (node->left != nullptr) stack.push_back(make_tuple(node->left, d + 1, false));
                }
            }
            // No node is this deep, so every level has been searched.
            if (reached.empty()) return best;
        }
    }
};
