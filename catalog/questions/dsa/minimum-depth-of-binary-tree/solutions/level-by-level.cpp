#include <vector>
using namespace std;

class Solution {
public:
    int minDepth(TreeNode* root) {
        if (root == nullptr) return 0;
        vector<TreeNode*> level = {root};
        int depth = 0;
        while (!level.empty()) {
            depth++;
            vector<TreeNode*> nextLevel;
            for (TreeNode* node : level) {
                if (node->left == nullptr && node->right == nullptr) return depth;
                if (node->left != nullptr) nextLevel.push_back(node->left);
                if (node->right != nullptr) nextLevel.push_back(node->right);
            }
            level = nextLevel;
        }
        return depth;
    }
};
