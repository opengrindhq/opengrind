#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructFromPrePost(vector<int>& preorder, vector<int>& postorder) {
        unordered_map<int, int> position;
        for (int i = 0; i < (int)postorder.size(); i++) position[postorder[i]] = i;
        return build(preorder, position, 0, 0, (int)preorder.size());
    }

private:
    TreeNode* build(vector<int>& preorder, unordered_map<int, int>& position, int preStart, int postStart, int size) {
        if (size == 0) return nullptr;
        int value = preorder[preStart];
        if (size == 1) {
            TreeNode* leaf = new TreeNode(value);
            return leaf;
        }
        int leftRoot = preorder[preStart + 1];
        int leftEnd = position[leftRoot];
        int leftSize = leftEnd - postStart + 1;
        int rightSize = size - 1 - leftSize;
        TreeNode* root = new TreeNode(value);
        root->left = build(preorder, position, preStart + 1, postStart, leftSize);
        root->right = build(preorder, position, preStart + 1 + leftSize, postStart + leftSize, rightSize);
        return root;
    }
};
