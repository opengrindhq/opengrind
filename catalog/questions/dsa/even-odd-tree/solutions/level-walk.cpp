#include <queue>
using namespace std;

class Solution {
public:
    bool isEvenOddTree(TreeNode* root) {
        queue<TreeNode*> row;
        row.push(root);
        int level = 0;
        while (!row.empty()) {
            bool hasPrev = false;
            long long prev = 0;
            int width = row.size();
            queue<TreeNode*> below;
            for (int i = 0; i < width; i++) {
                TreeNode* node = row.front();
                row.pop();
                long long v = node->val;
                if (level % 2 == 0) {
                    if (v % 2 == 0 || (hasPrev && v <= prev)) return false;
                } else {
                    if (v % 2 != 0 || (hasPrev && v >= prev)) return false;
                }
                hasPrev = true;
                prev = v;
                if (node->left) below.push(node->left);
                if (node->right) below.push(node->right);
            }
            row = below;
            level++;
        }
        return true;
    }
};
