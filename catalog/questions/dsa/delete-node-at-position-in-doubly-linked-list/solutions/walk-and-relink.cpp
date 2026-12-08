class Solution {
public:
    Node* deleteAt(Node* head, int position) {
        Node* node = head;
        for (int i = 0; i < position; i++) node = node->next;
        if (node->prev == nullptr) head = node->next;
        else node->prev->next = node->next;
        if (node->next != nullptr) node->next->prev = node->prev;
        return head;
    }
};
