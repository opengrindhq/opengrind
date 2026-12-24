#include <cstdlib>
#include <utility>
using namespace std;

class Solution {
public:
    int distributeCoins(TreeNode* root) {
        moves = 0;
        visit(root);
        return moves;
    }

private:
    int moves = 0;

    // Coins and nodes in the branch hanging from node, node included.
    pair<int, int> branch(TreeNode* node) {
        if (node == nullptr) return {0, 0};
        pair<int, int> l = branch(node->left);
        pair<int, int> r = branch(node->right);
        return {node->val + l.first + r.first, 1 + l.second + r.second};
    }

    // Price the edge above each child, then go down into that child.
    void visit(TreeNode* node) {
        if (node == nullptr) return;
        for (TreeNode* child : {node->left, node->right}) {
            if (child != nullptr) {
                pair<int, int> counts = branch(child);
                int coins = counts.first;
                int nodes = counts.second;
                int gap = abs(coins - nodes);
                moves += gap;
                visit(child);
            }
        }
    }
};
