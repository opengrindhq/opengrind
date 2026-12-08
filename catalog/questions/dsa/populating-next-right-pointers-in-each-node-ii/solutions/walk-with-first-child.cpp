class Solution {
public:
    Node* connect(Node* root) {
        Node* start = root;
        while (start) {
            Node* first = nullptr;
            Node* prev = nullptr;
            for (Node* node = start; node; node = node->next) {
                Node* kids[2] = {node->left, node->right};
                for (Node* child : kids) {
                    if (!child) continue;
                    if (prev) prev->next = child;
                    else first = child;
                    prev = child;
                }
            }
            start = first;
        }
        return root;
    }
};
