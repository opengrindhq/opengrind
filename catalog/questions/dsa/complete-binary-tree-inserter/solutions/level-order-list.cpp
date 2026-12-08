#include <vector>
using namespace std;

class CBTInserter {
public:
    CBTInserter(TreeNode* root) : root(root) {
        nodes.push_back(root);
        for (size_t i = 0; i < nodes.size(); i++) {
            if (nodes[i]->left) nodes.push_back(nodes[i]->left);
            if (nodes[i]->right) nodes.push_back(nodes[i]->right);
        }
    }

    int insert(int val) {
        TreeNode* child = new TreeNode(val, nullptr, nullptr);
        TreeNode* parent = nodes[(nodes.size() - 1) / 2];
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
    vector<TreeNode*> nodes;
};
