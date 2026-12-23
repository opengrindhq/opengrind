#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rightSideView(TreeNode* root) {
        vector<int> result;
        visit(root, 0, result);
        return result;
    }

private:
    void visit(TreeNode* node, int depth, vector<int>& result) {
        if (node == nullptr) return;
        // result holds one value for each depth met so far, so the two are equal only at a new depth.
        if (depth == (int)result.size()) result.push_back(node->val);
        int below = depth + 1;
        visit(node->right, below, result);
        visit(node->left, below, result);
    }
};
