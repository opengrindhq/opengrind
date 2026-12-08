#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leftSideView(TreeNode* root) {
        vector<int> result;
        record(root, 0, result);
        return result;
    }

private:
    void record(TreeNode* node, int depth, vector<int>& result) {
        if (node == nullptr) return;
        if (depth == (int)result.size()) result.push_back(node->val);
        record(node->left, depth + 1, result);
        record(node->right, depth + 1, result);
    }
};
