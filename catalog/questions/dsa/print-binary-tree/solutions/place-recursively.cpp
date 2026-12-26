#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<string>> printTree(TreeNode* root) {
        int h = height(root);
        int cols = (1 << (h + 1)) - 1;
        vector<vector<string>> grid(h + 1, vector<string>(cols, ""));
        place(root, 0, (1 << h) - 1, h, grid);
        return grid;
    }

private:
    int height(TreeNode* node) {
        if (!node) return -1;
        return 1 + max(height(node->left), height(node->right));
    }

    void place(TreeNode* node, int row, int col, int h, vector<vector<string>>& grid) {
        grid[row][col] = to_string(node->val);
        if (!node->left && !node->right) return;
        int step = 1 << (h - row - 1);
        if (node->left) place(node->left, row + 1, col - step, h, grid);
        if (node->right) place(node->right, row + 1, col + step, h, grid);
    }
};
