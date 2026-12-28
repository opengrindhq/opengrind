#include <vector>
#include <stack>
using namespace std;

class Solution {
    struct Node {
        int val;
        Node* left = nullptr;
        Node* right = nullptr;
        Node(int v) : val(v) {}
    };

    Node* insert(Node* top, int value) {
        Node* leaf = new Node(value);
        if (!top) return leaf;
        Node* node = top;
        while (true) {
            if (value < node->val) {
                if (!node->left) {
                    node->left = leaf;
                    return top;
                }
                node = node->left;
            } else {
                if (!node->right) {
                    node->right = leaf;
                    return top;
                }
                node = node->right;
            }
        }
    }

    Node* remove(Node* root, int target) {
        Node* parent = nullptr;
        Node* cur = root;
        while (cur->val != target) {
            parent = cur;
            cur = target < cur->val ? cur->left : cur->right;
        }

        Node* replacement;
        if (!cur->left || !cur->right) {
            replacement = cur->left ? cur->left : cur->right;
        } else {
            Node* above = cur;
            Node* smallest = cur->right;
            while (smallest->left) {
                above = smallest;
                smallest = smallest->left;
            }
            if (above == cur) {
                smallest->left = cur->left;  // It keeps its own right side.
            } else {
                above->left = smallest->right;
                smallest->left = cur->left;
                smallest->right = cur->right;
            }
            replacement = smallest;
        }

        if (!parent) return replacement;
        if (parent->left == cur) parent->left = replacement;
        else parent->right = replacement;
        return root;
    }

    vector<int> preorder(Node* root) {
        vector<int> out;
        std::stack<Node*> stack;
        if (root) stack.push(root);
        while (!stack.empty()) {
            Node* node = stack.top();
            stack.pop();
            out.push_back(node->val);
            if (node->right) stack.push(node->right);
            if (node->left) stack.push(node->left);
        }
        return out;
    }

public:
    vector<int> preorderAfterDelete(vector<int>& values, int target) {
        Node* tree = nullptr;
        for (int value : values) {
            tree = insert(tree, value);
        }
        tree = remove(tree, target);
        return preorder(tree);
    }
};
