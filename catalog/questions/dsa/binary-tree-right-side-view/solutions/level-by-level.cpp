#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rightSideView(TreeNode* root) {
        vector<int> result;
        vector<TreeNode*> level;
        if (root != nullptr) level.push_back(root);
        while (!level.empty()) {
            // level reads left to right, so its last node is the one furthest right.
            result.push_back(level.back()->val);
            vector<TreeNode*> nextLevel;
            for (TreeNode* node : level) {
                if (node->left != nullptr) nextLevel.push_back(node->left);
                if (node->right != nullptr) nextLevel.push_back(node->right);
            }
            level = nextLevel;
        }
        return result;
    }
};
