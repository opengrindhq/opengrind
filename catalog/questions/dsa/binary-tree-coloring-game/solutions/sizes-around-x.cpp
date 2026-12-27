#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool btreeGameWinningMove(TreeNode* root, int n, int x) {
        int leftSize = 0, rightSize = 0;
        subtreeSize(root, x, leftSize, rightSize);
        // Whatever is not x and not below x is in the third piece.
        int above = n - 1 - leftSize - rightSize;
        int biggest = max({leftSize, rightSize, above});
        return biggest > n / 2;
    }

    int subtreeSize(TreeNode* node, int x, int& leftSize, int& rightSize) {
        if (node == nullptr) return 0;
        int left = subtreeSize(node->left, x, leftSize, rightSize);
        int right = subtreeSize(node->right, x, leftSize, rightSize);
        if (node->val == x) {
            leftSize = left;
            rightSize = right;
        }
        int size = 1 + left + right;
        return size;
    }
};
