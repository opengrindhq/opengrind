#include <optional>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestValues(TreeNode* root) {
        vector<int> result;
        int depth = 0;
        while (true) {
            optional<int> best;
            vector<pair<TreeNode*, int>> stack;
            if (root != nullptr) stack.push_back({root, 0});
            while (!stack.empty()) {
                auto [node, here] = stack.back();
                stack.pop_back();
                if (here == depth && (!best || node->val > *best)) {
                    best = node->val;
                }
                for (TreeNode* child : {node->left, node->right}) {
                    if (child != nullptr) stack.push_back({child, here + 1});
                }
            }
            // No node is this deep, so the row above was the last one.
            if (!best) return result;
            result.push_back(*best);
            depth++;
        }
    }
};
