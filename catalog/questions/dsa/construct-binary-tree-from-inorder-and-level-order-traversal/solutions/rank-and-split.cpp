#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* constructTree(vector<int>& inorder, vector<int>& levelOrder) {
        // rank maps each value to its place in the level order: a smaller place is never lower in the tree.
        unordered_map<int, int> rank;
        for (int place = 0; place < (int)levelOrder.size(); place++) rank[levelOrder[place]] = place;
        return build(inorder, rank, 0, (int)inorder.size());
    }

private:
    // inorder[lo..hi-1] holds one whole subtree.
    TreeNode* build(const vector<int>& inorder, const unordered_map<int, int>& rank, int lo, int hi) {
        int size = hi - lo;
        if (size == 0) return nullptr;
        int top = lo;
        int best = rank.at(inorder[lo]);
        for (int i = lo + 1; i < hi; i++) {
            int place = rank.at(inorder[i]);
            if (place < best) {
                top = i;
                best = place;
            }
        }
        int rootValue = inorder[top];
        TreeNode* root = new TreeNode(rootValue);
        root->left = build(inorder, rank, lo, top);
        root->right = build(inorder, rank, top + 1, hi);
        return root;
    }
};
