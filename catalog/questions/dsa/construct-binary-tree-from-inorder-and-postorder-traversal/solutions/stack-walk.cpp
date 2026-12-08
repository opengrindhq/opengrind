#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& inorder, vector<int>& postorder) {
        int n = postorder.size();
        if (n == 0) return nullptr;
        TreeNode* root = new TreeNode(postorder[n - 1]);
        vector<TreeNode*> stack{root};
        int i = n - 1;
        for (int k = n - 2; k >= 0; k--) {
            TreeNode* node = new TreeNode(postorder[k]);
            TreeNode* parent = nullptr;
            while (!stack.empty() && stack.back()->val == inorder[i]) {
                parent = stack.back();
                stack.pop_back();
                i--;
            }
            if (parent != nullptr) {
                parent->left = node;
            } else {
                stack.back()->right = node;
            }
            stack.push_back(node);
        }
        return root;
    }
};
