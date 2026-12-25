#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& pre, vector<bool>& leaf) {
        int pos = 0;
        return build(pre, leaf, pos);
    }

private:
    // pos is a reference, so every call moves the same position.
    TreeNode* build(vector<int>& pre, vector<bool>& leaf, int& pos) {
        int i = pos;
        // Move on before building the children: they read from here.
        pos++;
        int value = pre[i];
        if (leaf[i]) return new TreeNode(value, nullptr, nullptr);
        TreeNode* left = build(pre, leaf, pos);
        // The left subtree is complete, so pos is now at the first value of the right one.
        TreeNode* right = build(pre, leaf, pos);
        return new TreeNode(value, left, right);
    }
};
