#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> levelOrder(TreeNode* root) {
        vector<vector<int>> result;
        vector<TreeNode*> level;
        if (root != nullptr) {
            level.push_back(root);
        }
        while (!level.empty()) {
            vector<int> values;
            vector<TreeNode*> nextLevel;
            for (TreeNode* node : level) {
                values.push_back(node->val);
                if (node->left != nullptr) {
                    nextLevel.push_back(node->left);
                }
                if (node->right != nullptr) {
                    nextLevel.push_back(node->right);
                }
            }
            result.push_back(values);
            level = nextLevel;
        }
        return result;
    }
};
