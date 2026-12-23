#include <vector>
using namespace std;

class BSTIterator {
    // Nodes still waiting to be returned; the top is the next value.
    vector<TreeNode*> stack;

    void pushLeft(TreeNode* node) {
        while (node != nullptr) {
            stack.push_back(node);
            node = node->left;
        }
    }

public:
    BSTIterator(TreeNode* root) {
        pushLeft(root);
    }

    int next() {
        TreeNode* node = stack.back();
        stack.pop_back();
        pushLeft(node->right);
        return node->val;
    }

    bool hasNext() {
        return !stack.empty();
    }
};
