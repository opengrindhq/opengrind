#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& pre, vector<bool>& leaf) {
        int pos = 0;
        return build(pre, leaf, pos);
    }

private:
    TreeNode* build(vector<int>& pre, vector<bool>& leaf, int& pos) {
        int i = pos++;
        if (leaf[i]) return new TreeNode(pre[i], nullptr, nullptr);
        TreeNode* left = build(pre, leaf, pos);
        TreeNode* right = build(pre, leaf, pos);
        return new TreeNode(pre[i], left, right);
    }
};
