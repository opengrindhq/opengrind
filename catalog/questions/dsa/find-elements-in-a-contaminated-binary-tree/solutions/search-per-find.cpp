#include <stack>
#include <utility>
using namespace std;

class FindElements {
    TreeNode* root;

public:
    FindElements(TreeNode* root) : root(root) {}

    bool find(int target) {
        // Walk the tree again for every call, passing each node's value down from its parent.
        std::stack<pair<TreeNode*, int>> stack;
        stack.push({root, 0});
        while (!stack.empty()) {
            auto [node, value] = stack.top();
            stack.pop();
            if (value == target) return true;
            if (node->left != nullptr) stack.push({node->left, 2 * value + 1});
            if (node->right != nullptr) stack.push({node->right, 2 * value + 2});
        }
        return false;
    }
};
