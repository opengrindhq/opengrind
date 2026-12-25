#include <vector>
using namespace std;

struct Found {
    TreeNode* node;
    int depth;
    TreeNode* parent;
};

class Solution {
public:
    TreeNode* replaceValueInTree(TreeNode* root) {
        // Record every node with its depth and parent.
        vector<Found> found;
        vector<Found> stack{{root, 0, nullptr}};
        while (!stack.empty()) {
            Found entry = stack.back();
            stack.pop_back();
            found.push_back(entry);
            for (TreeNode* child : {entry.node->left, entry.node->right}) {
                if (child) {
                    stack.push_back({child, entry.depth + 1, entry.node});
                }
            }
        }
        // Work out every new value before writing any, so each total reads original values.
        vector<int> totals;
        for (const Found& entry : found) {
            vector<TreeNode*> cousins;
            for (const Found& other : found) {
                if (other.depth == entry.depth && other.parent != entry.parent) {
                    cousins.push_back(other.node);
                }
            }
            int total = 0;
            for (TreeNode* cousin : cousins) {
                total += cousin->val;
            }
            totals.push_back(total);
        }
        for (size_t i = 0; i < found.size(); i++) {
            found[i].node->val = totals[i];
        }
        return root;
    }
};
