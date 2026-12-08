#include <vector>
using namespace std;

class Solution {
public:
    Node* treeToDll(Node* root) {
        Node* head = nullptr;
        Node* prev = nullptr;
        vector<Node*> stack;
        Node* cur = root;
        while (!stack.empty() || cur) {
            while (cur) {
                stack.push_back(cur);
                cur = cur->left;
            }
            cur = stack.back();
            stack.pop_back();
            Node* nxt = cur->right;
            cur->left = prev;
            if (prev) prev->right = cur;
            else head = cur;
            prev = cur;
            cur = nxt;
        }
        return head;
    }
};
