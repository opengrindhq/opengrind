#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> levelOrderBottom(TreeNode* root) {
        vector<vector<int>> groups;
        if (root == nullptr) {
            return groups;
        }
        int depth = 0;
        while (true) {
            // One walk from the root, which keeps only the values at this depth.
            vector<int> values;
            vector<pair<TreeNode*, int>> stack = {{root, 0}};
            while (!stack.empty()) {
                auto [node, here] = stack.back();
                stack.pop_back();
                if (here == depth) {
                    values.push_back(node->val);
                } else {
                    // Push right first so the left child is popped first and the group stays left to right.
                    if (node->right != nullptr) {
                        stack.push_back({node->right, here + 1});
                    }
                    if (node->left != nullptr) {
                        stack.push_back({node->left, here + 1});
                    }
                }
            }
            if (values.empty()) {
                break;
            }
            groups.push_back(values);
            depth++;
        }
        reverse(groups.begin(), groups.end());
        return groups;
    }
};
