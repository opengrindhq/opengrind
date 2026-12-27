#include <queue>
using namespace std;

class CBTInserter {
public:
    CBTInserter(TreeNode* root) : root(root) {}

    int insert(int val) {
        std::queue<TreeNode*> queue;
        queue.push(root);
        while (!queue.empty()) {
            TreeNode* node = queue.front();
            queue.pop();
            if (node->left == nullptr) {
                node->left = new TreeNode(val, nullptr, nullptr);
                return node->val;
            }
            if (node->right == nullptr) {
                node->right = new TreeNode(val, nullptr, nullptr);
                return node->val;
            }
            queue.push(node->left);
            queue.push(node->right);
        }
        return -1;  // never reached: a tree always has a free spot
    }

    TreeNode* getRoot() {
        return root;
    }

private:
    TreeNode* root;
};
