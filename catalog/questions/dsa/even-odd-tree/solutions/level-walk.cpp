#include <queue>
using namespace std;

class Solution {
public:
    bool isEvenOddTree(TreeNode* root) {
        queue<TreeNode*> row, below;
        below.push(root);
        int level = -1;
        while (!below.empty()) {
            swap(row, below);  // row was emptied by the last pass, so below starts empty
            level++;
            bool wantsOdd = level % 2 == 0;  // level 0 holds odd values, level 1 even ones, and so on
            bool hasPrev = false;  // a new level starts with nothing to compare against
            int prev = 0;
            int width = row.size();
            for (int i = 0; i < width; i++) {
                TreeNode* node = row.front();
                row.pop();
                int value = node->val;
                if (wantsOdd) {
                    if (value % 2 == 0 || (hasPrev && value <= prev)) return false;
                } else {
                    if (value % 2 != 0 || (hasPrev && value >= prev)) return false;
                }
                hasPrev = true;
                prev = value;
                if (node->left) below.push(node->left);
                if (node->right) below.push(node->right);
            }
        }
        return true;
    }
};
