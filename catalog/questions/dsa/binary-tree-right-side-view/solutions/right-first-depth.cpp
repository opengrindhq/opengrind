#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rightSideView(TreeNode* root) {
        vector<int> result;
        collect(root, 0, result);
        return result;
    }

private:
    void collect(TreeNode* node, int depth, vector<int>& result) {
        if (node == nullptr) return;
        if (depth == (int)result.size()) result.push_back(node->val);
        collect(node->right, depth + 1, result);
        collect(node->left, depth + 1, result);
    }
};
