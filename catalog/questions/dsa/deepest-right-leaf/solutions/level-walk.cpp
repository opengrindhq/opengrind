#include <queue>
#include <tuple>
using namespace std;

class Solution {
public:
    int deepestRightLeaf(TreeNode* tree) {
        int best = -1, bestDepth = -1;
        queue<tuple<TreeNode*, int, bool>> pending;
        pending.push(make_tuple(tree, 0, false));
        while (!pending.empty()) {
            auto [node, depth, isRight] = pending.front();
            pending.pop();
            bool isLeaf = node->left == nullptr && node->right == nullptr;
            if (isLeaf && isRight && depth >= bestDepth) {
                best = node->val;
                bestDepth = depth;
            }
            if (node->left != nullptr) pending.push(make_tuple(node->left, depth + 1, false));
            if (node->right != nullptr) pending.push(make_tuple(node->right, depth + 1, true));
        }
        return best;
    }
};
