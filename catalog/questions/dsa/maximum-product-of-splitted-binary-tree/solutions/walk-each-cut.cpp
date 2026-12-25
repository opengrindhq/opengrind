#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    long long pieceTotal(TreeNode* top) {
        long long total = 0;
        vector<TreeNode*> stack{top};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            total += node->val;
            for (TreeNode* child : {node->left, node->right}) {
                if (child) stack.push_back(child);
            }
        }
        return total;
    }

public:
    int maxProduct(TreeNode* root) {
        long long whole = pieceTotal(root);
        long long best = 0;
        vector<TreeNode*> waiting{root};
        while (!waiting.empty()) {
            TreeNode* above = waiting.back();
            waiting.pop_back();
            for (TreeNode* below : {above->left, above->right}) {
                if (!below) continue;
                waiting.push_back(below);
                // Cut the edge above this node, and walk everything under the cut from scratch.
                long long piece = pieceTotal(below);
                long long rest = whole - piece;
                long long product = piece * rest;
                best = max(best, product);
            }
        }
        return (int)(best % 1000000007LL);
    }
};
