#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> zigzagLevelOrder(TreeNode* root) {
        vector<vector<int>> result;
        vector<TreeNode*> level;
        if (root != nullptr) {
            level.push_back(root);
        }
        bool leftToRight = true;
        while (!level.empty()) {
            vector<int> values;
            for (TreeNode* node : level) {
                values.push_back(node->val);
            }
            if (!leftToRight) {
                reverse(values.begin(), values.end());
            }
            result.push_back(values);
            vector<TreeNode*> next;
            for (TreeNode* node : level) {
                if (node->left != nullptr) {
                    next.push_back(node->left);
                }
                if (node->right != nullptr) {
                    next.push_back(node->right);
                }
            }
            level = next;
            leftToRight = !leftToRight;
        }
        return result;
    }
};
