#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int goodNodes(TreeNode* root) {
        if (root == nullptr) {
            return 0;
        }
        // Record each node's parent by walking the tree once.
        unordered_map<TreeNode*, TreeNode*> parent;
        vector<TreeNode*> nodes;
        vector<TreeNode*> stack = {root};
        while (!stack.empty()) {
            TreeNode* node = stack.back();
            stack.pop_back();
            nodes.push_back(node);
            for (TreeNode* child : {node->left, node->right}) {
                if (child != nullptr) {
                    parent[child] = node;
                    stack.push_back(child);
                }
            }
        }
        int count = 0;
        for (TreeNode* node : nodes) {
            bool good = true;
            TreeNode* current = node;
            while (current != nullptr) {
                int value = current->val;
                if (value > node->val) {
                    good = false;
                    break;
                }
                current = current == root ? nullptr : parent[current];
            }
            if (good) {
                count++;
            }
        }
        return count;
    }
};
