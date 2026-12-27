#include <vector>
using namespace std;

class CBTInserter {
public:
    CBTInserter(TreeNode* root) : root(root) {
        nodes.push_back(root);
        // The loop also reaches the nodes it adds.
        for (size_t i = 0; i < nodes.size(); i++) {
            TreeNode* node = nodes[i];
            if (node->left != nullptr) nodes.push_back(node->left);
            if (node->right != nullptr) nodes.push_back(node->right);
        }
    }

    int insert(int val) {
        TreeNode* child = new TreeNode(val, nullptr, nullptr);
        int k = nodes.size();  // the position the new node takes
        int p = (k - 1) / 2;   // the position of its parent
        TreeNode* parent = nodes[p];
        if (parent->left == nullptr) {
            parent->left = child;
        } else {
            parent->right = child;
        }
        nodes.push_back(child);
        return parent->val;
    }

    TreeNode* getRoot() {
        return root;
    }

private:
    TreeNode* root;
    vector<TreeNode*> nodes;  // every node in level order
};
