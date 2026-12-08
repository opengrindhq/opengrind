#include <vector>
using namespace std;

class Solution {
public:
    vector<int> cornerValues(TreeNode* root) {
        vector<int> result;
        vector<TreeNode*> level;
        if (root != nullptr) level.push_back(root);
        while (!level.empty()) {
            result.push_back(level.front()->val);
            if (level.size() > 1) result.push_back(level.back()->val);
            vector<TreeNode*> next;
            for (TreeNode* node : level) {
                if (node->left) next.push_back(node->left);
                if (node->right) next.push_back(node->right);
            }
            level = next;
        }
        return result;
    }
};
