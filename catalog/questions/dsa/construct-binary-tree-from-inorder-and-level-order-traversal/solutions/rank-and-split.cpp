#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructTree(vector<int>& inorder, vector<int>& levelOrder) {
        unordered_map<int, int> rank;
        for (int i = 0; i < (int)levelOrder.size(); i++) rank[levelOrder[i]] = i;
        return build(inorder, rank, 0, (int)inorder.size());
    }

private:
    TreeNode* build(const vector<int>& inorder, const unordered_map<int, int>& rank, int lo, int hi) {
        if (lo >= hi) return nullptr;
        int top = lo;
        for (int i = lo + 1; i < hi; i++) {
            if (rank.at(inorder[i]) < rank.at(inorder[top])) top = i;
        }
        TreeNode* root = new TreeNode(inorder[top]);
        root->left = build(inorder, rank, lo, top);
        root->right = build(inorder, rank, top + 1, hi);
        return root;
    }
};
