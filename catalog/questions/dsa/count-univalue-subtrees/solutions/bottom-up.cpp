using namespace std;

class Solution {
public:
    int countUnivalueSubtrees(TreeNode* root) {
        count = 0;
        isUnivalue(root);
        return count;
    }

private:
    int count = 0;

    // True when the subtree under node holds one value; counts each such subtree.
    bool isUnivalue(TreeNode* node) {
        if (node == nullptr) return true;
        // Ask both sides before deciding, so every subtree below gets counted.
        bool leftOk = isUnivalue(node->left);
        bool rightOk = isUnivalue(node->right);
        bool leftSame = node->left == nullptr || node->left->val == node->val;
        bool rightSame = node->right == nullptr || node->right->val == node->val;
        bool univalue = leftOk && rightOk && leftSame && rightSame;
        if (univalue) count++;
        return univalue;
    }
};
