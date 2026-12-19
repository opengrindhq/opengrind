#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    TreeNode* buildTree(vector<int>& preorder, vector<int>& inorder) {
        // A piece is a node and the preorder and inorder lists of its subtree.
        struct Piece {
            TreeNode* node;
            vector<int> pre;
            vector<int> ino;
        };
        TreeNode* root = new TreeNode(preorder[0]);
        vector<Piece> work = {{root, preorder, inorder}};
        while (!work.empty()) {
            Piece piece = work.back();
            work.pop_back();
            TreeNode* node = piece.node;
            const vector<int>& pre = piece.pre;
            const vector<int>& ino = piece.ino;
            int k = (int)(find(ino.begin(), ino.end(), pre[0]) - ino.begin());
            vector<int> leftPre(pre.begin() + 1, pre.begin() + k + 1);
            vector<int> leftIno(ino.begin(), ino.begin() + k);
            vector<int> rightPre(pre.begin() + k + 1, pre.end());
            vector<int> rightIno(ino.begin() + k + 1, ino.end());
            if (!leftPre.empty()) {
                node->left = new TreeNode(leftPre[0]);
                work.push_back({node->left, leftPre, leftIno});
            }
            if (!rightPre.empty()) {
                node->right = new TreeNode(rightPre[0]);
                work.push_back({node->right, rightPre, rightIno});
            }
        }
        return root;
    }
};
