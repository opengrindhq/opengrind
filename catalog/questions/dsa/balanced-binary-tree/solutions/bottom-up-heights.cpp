#include <algorithm>
#include <cstdlib>
using namespace std;

class Solution {
public:
    bool isBalanced(TreeNode* root) {
        return height(root) != -1;
    }

private:
    // Returns the height, or -1 when some node below is unbalanced.
    int height(TreeNode* node) {
        if (node == nullptr) return 0;
        int left = height(node->left);
        if (left < 0) return -1;
        int right = height(node->right);
        if (right < 0) return -1;
        int gap = abs(left - right);
        if (gap > 1) return -1;
        int taller = max(left, right);
        return 1 + taller;
    }
};
