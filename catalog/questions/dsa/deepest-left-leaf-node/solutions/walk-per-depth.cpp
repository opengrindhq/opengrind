#include <algorithm>
#include <stack>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int deepestLeftLeaf(TreeNode* root) {
        int best = -1;
        int depth = 0;
        while (true) {
            depth++;
            int levelBest = -1;
            vector<TreeNode*> reached;
            stack<tuple<TreeNode*, int, bool>> stack;
            stack.push({root, 1, false});
            while (!stack.empty()) {
                auto [node, d, isLeft] = stack.top();
                stack.pop();
                if (d == depth) {
                    reached.push_back(node);
                    if (isLeft && !node->left && !node->right) {
                        levelBest = max(levelBest, node->val);
                    }
                } else {
                    if (node->left) stack.push({node->left, d + 1, true});
                    if (node->right) stack.push({node->right, d + 1, false});
                }
            }
            // No node is this deep, so the walk before this one was the last useful one.
            if (reached.empty()) return best;
            if (levelBest != -1) best = levelBest;
        }
    }
};
