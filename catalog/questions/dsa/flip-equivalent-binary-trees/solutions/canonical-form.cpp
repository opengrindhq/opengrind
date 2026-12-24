class Solution {
public:
    bool flipEquiv(TreeNode* root1, TreeNode* root2) {
        return form(root1) == form(root2);
    }

private:
    // A node's form is its value and the sorted forms of its two children. A missing child has the empty form.
    // Sorting the children removes every flip, so equal forms mean the trees are flip equivalent.
    string form(TreeNode* node) {
        if (node == nullptr) return "";
        string first = form(node->left), second = form(node->right);
        if (second < first) swap(first, second);
        return to_string(node->val) + "(" + first + "," + second + ")";
    }
};
