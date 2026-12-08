#include <vector>

class Solution {
public:
    Node* toList(Node* root) {
        Node* head = nullptr;
        Node* last = nullptr;
        Node* node = root;
        std::vector<Node*> stack;
        while (!stack.empty() || node) {
            while (node) {
                stack.push_back(node);
                node = node->left;
            }
            node = stack.back();
            stack.pop_back();
            Node* after = node->right;
            if (last) last->right = node;
            else head = node;
            node->left = last;
            last = node;
            node = after;
        }
        return head;
    }
};
