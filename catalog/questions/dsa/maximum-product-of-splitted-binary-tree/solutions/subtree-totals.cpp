#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProduct(TreeNode* root) {
        // Breadth-first order: every parent comes before its children.
        vector<TreeNode*> nodes{root};
        vector<int> parent{-1};
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* node = nodes[i];
            if (node->left) {
                nodes.push_back(node->left);
                parent.push_back((int)i);
            }
            if (node->right) {
                nodes.push_back(node->right);
                parent.push_back((int)i);
            }
        }
        // Going backwards, each node's piece is complete before it is added into its parent's.
        vector<long long> sums;
        for (TreeNode* node : nodes) sums.push_back(node->val);
        for (size_t j = nodes.size() - 1; j > 0; j--) {
            long long done = sums[j];
            sums[parent[j]] += done;
        }
        long long total = sums[0];
        // Every node but the root has an edge above it to cut.
        long long best = 0;
        for (size_t cut = 1; cut < nodes.size(); cut++) {
            long long piece = sums[cut];
            long long rest = total - piece;
            long long product = piece * rest;
            best = max(best, product);
        }
        return (int)(best % 1000000007LL);
    }
};
