class Solution {
public:
    Node* treeToDll(Node* root) {
        Node* head = nullptr;
        Node* prev = nullptr;
        Node* cur = root;
        while (cur != nullptr) {
            if (cur->left == nullptr) {
                Node* nxt = cur->right;
                if (prev == nullptr) head = cur;
                else { prev->right = cur; cur->left = prev; }
                prev = cur;
                cur = nxt;
            } else {
                Node* pred = cur->left;
                while (pred->right != nullptr && pred->right != cur) pred = pred->right;
                if (pred->right == nullptr) {
                    pred->right = cur;
                    cur = cur->left;
                } else {
                    pred->right = nullptr;
                    Node* nxt = cur->right;
                    if (prev == nullptr) head = cur;
                    else { prev->right = cur; cur->left = prev; }
                    prev = cur;
                    cur = nxt;
                }
            }
        }
        return head;
    }
};
