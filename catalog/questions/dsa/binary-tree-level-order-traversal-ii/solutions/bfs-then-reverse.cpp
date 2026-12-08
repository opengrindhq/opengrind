#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> levelOrderBottom(TreeNode* root) {
        vector<vector<int>> levels;
        vector<TreeNode*> frontier;
        if (root != nullptr) {
            frontier.push_back(root);
        }
        while (!frontier.empty()) {
            vector<int> values;
            vector<TreeNode*> next;
            for (TreeNode* node : frontier) {
                values.push_back(node->val);
                if (node->left != nullptr) {
                    next.push_back(node->left);
                }
                if (node->right != nullptr) {
                    next.push_back(node->right);
                }
            }
            levels.push_back(values);
            frontier = next;
        }
        reverse(levels.begin(), levels.end());
        return levels;
    }
};
