#include <vector>
using namespace std;

class Solution {
public:
    int findBottomLeftValue(TreeNode* root) {
        vector<TreeNode*> row{root};
        while (true) {
            vector<TreeNode*> below;
            for (TreeNode* node : row) {
                if (node->left) below.push_back(node->left);
                if (node->right) below.push_back(node->right);
            }
            if (below.empty()) return row[0]->val;
            row = below;
        }
    }
};
