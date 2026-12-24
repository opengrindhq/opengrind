#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructFromPrePost(vector<int>& preorder, vector<int>& postorder) {
        if (preorder.empty()) return nullptr;
        int value = preorder[0];
        if (preorder.size() == 1) {
            TreeNode* leaf = new TreeNode(value);
            return leaf;
        }
        // The left side starts right after the root in preorder and ends at the left root's place in postorder.
        int leftRoot = preorder[1];
        int leftSize = (int)(find(postorder.begin(), postorder.end(), leftRoot) - postorder.begin()) + 1;
        vector<int> leftPre(preorder.begin() + 1, preorder.begin() + 1 + leftSize);
        vector<int> leftPost(postorder.begin(), postorder.begin() + leftSize);
        vector<int> rightPre(preorder.begin() + 1 + leftSize, preorder.end());
        vector<int> rightPost(postorder.begin() + leftSize, postorder.end() - 1);
        TreeNode* root = new TreeNode(value);
        root->left = constructFromPrePost(leftPre, leftPost);
        root->right = constructFromPrePost(rightPre, rightPost);
        return root;
    }
};
