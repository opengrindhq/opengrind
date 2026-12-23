#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& inorder, vector<int>& postorder) {
        return build(inorder, postorder, 0, inorder.size(), 0, postorder.size());
    }

private:
    // Positions inLo to inHi - 1 of inorder and postLo to postHi - 1 of postorder describe the same subtree.
    TreeNode* build(vector<int>& inorder, vector<int>& postorder, int inLo, int inHi, int postLo, int postHi) {
        if (inLo >= inHi) return nullptr;
        int rootAt = postHi - 1;
        int rootValue = postorder[rootAt];
        int mid = inLo;
        while (inorder[mid] != rootValue) {
            mid++;
        }
        int leftSize = mid - inLo;
        int postMid = postLo + leftSize;
        TreeNode* node = new TreeNode(rootValue);
        node->left = build(inorder, postorder, inLo, mid, postLo, postMid);
        node->right = build(inorder, postorder, mid + 1, inHi, postMid, rootAt);
        return node;
    }
};
