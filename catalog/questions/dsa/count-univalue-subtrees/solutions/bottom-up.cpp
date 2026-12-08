using namespace std;

class Solution {
public:
    int countUnivalueSubtrees(TreeNode* root) {
        int count = 0;
        univalue(root, count);
        return count;
    }

private:
    // True when the subtree under node holds one value; counts each such subtree.
    bool univalue(TreeNode* node, int& count) {
        if (node == nullptr) return true;
        bool leftOk = univalue(node->left, count);
        bool rightOk = univalue(node->right, count);
        if (!leftOk || !rightOk) return false;
        if (node->left && node->left->val != node->val) return false;
        if (node->right && node->right->val != node->val) return false;
        count++;
        return true;
    }
};
