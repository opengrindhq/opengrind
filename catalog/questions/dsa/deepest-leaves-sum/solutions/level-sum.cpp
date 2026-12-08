#include <queue>
using namespace std;

class Solution {
public:
    int deepestLeavesSum(TreeNode* root) {
        queue<TreeNode*> level;
        level.push(root);
        int total = 0;
        while (!level.empty()) {
            total = 0;
            int size = level.size();
            for (int i = 0; i < size; i++) {
                TreeNode* node = level.front();
                level.pop();
                total += node->val;
                if (node->left) level.push(node->left);
                if (node->right) level.push(node->right);
            }
        }
        return total;
    }
};
