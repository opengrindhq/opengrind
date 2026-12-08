#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool btreeGameWinningMove(TreeNode* root, int n, int x) {
        int leftSize = 0, rightSize = 0;
        subtreeSize(root, x, leftSize, rightSize);
        int above = n - 1 - leftSize - rightSize;
        return max({leftSize, rightSize, above}) > n / 2;
    }

    int subtreeSize(TreeNode* node, int x, int& leftSize, int& rightSize) {
        if (node == nullptr) return 0;
        int left = subtreeSize(node->left, x, leftSize, rightSize);
        int right = subtreeSize(node->right, x, leftSize, rightSize);
        if (node->val == x) {
            leftSize = left;
            rightSize = right;
        }
        return 1 + left + right;
    }
};
