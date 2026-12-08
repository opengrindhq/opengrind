#include <vector>
using namespace std;

class BSTIterator {
    // Nodes still waiting to be returned; the top is the next value.
    vector<TreeNode*> pending;

    void pushLeft(TreeNode* node) {
        while (node != nullptr) {
            pending.push_back(node);
            node = node->left;
        }
    }

public:
    BSTIterator(TreeNode* root) {
        pushLeft(root);
    }

    int next() {
        TreeNode* node = pending.back();
        pending.pop_back();
        pushLeft(node->right);
        return node->val;
    }

    bool hasNext() {
        return !pending.empty();
    }
};
