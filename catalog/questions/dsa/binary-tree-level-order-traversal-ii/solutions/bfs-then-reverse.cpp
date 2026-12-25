#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> levelOrderBottom(TreeNode* root) {
        vector<TreeNode*> level;
        if (root != nullptr) {
            level.push_back(root);
        }
        vector<vector<int>> groups;
        while (!level.empty()) {
            vector<int> values;
            vector<TreeNode*> nextLevel;
            // Parents are read left to right, each adding its left child before its right one,
            // so the next depth comes out left to right too.
            for (TreeNode* node : level) {
                values.push_back(node->val);
                if (node->left != nullptr) {
                    nextLevel.push_back(node->left);
                }
                if (node->right != nullptr) {
                    nextLevel.push_back(node->right);
                }
            }
            groups.push_back(values);
            level = nextLevel;
        }
        // The groups were saved from the root down. The answer wants the deepest first.
        reverse(groups.begin(), groups.end());
        return groups;
    }
};
