#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> levelOrder(TreeNode* root) {
        vector<vector<int>> result;
        int depth = 0;
        while (true) {
            vector<int> values;
            vector<pair<TreeNode*, int>> stack;
            if (root != nullptr) {
                stack.push_back({root, 0});
            }
            while (!stack.empty()) {
                auto [node, here] = stack.back();
                stack.pop_back();
                if (here == depth) {
                    values.push_back(node->val);
                }
                // The right child goes on first so the left child is popped first: same-depth values come out left to right.
                for (TreeNode* child : {node->right, node->left}) {
                    if (child != nullptr) {
                        stack.push_back({child, here + 1});
                    }
                }
            }
            if (values.empty()) {
                return result;
            }
            result.push_back(values);
            depth++;
        }
    }
};
