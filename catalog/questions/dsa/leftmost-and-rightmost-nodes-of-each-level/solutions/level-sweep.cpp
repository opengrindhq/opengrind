#include <vector>
using namespace std;

class Solution {
public:
    vector<int> cornerValues(TreeNode* root) {
        vector<int> result;
        vector<TreeNode*> level;
        if (root != nullptr) level.push_back(root);
        while (!level.empty()) {
            // level reads left to right, so its first and last nodes are the two ends. A lone node is written once.
            result.push_back(level.front()->val);
            if (level.size() > 1) result.push_back(level.back()->val);
            vector<TreeNode*> nextLevel;
            for (TreeNode* node : level) {
                if (node->left) nextLevel.push_back(node->left);
                if (node->right) nextLevel.push_back(node->right);
            }
            level = nextLevel;
        }
        return result;
    }
};
