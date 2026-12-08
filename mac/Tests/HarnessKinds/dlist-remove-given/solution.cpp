class Solution {
public:
    Node* remove(Node* head, Node* target) {
        if (target->prev) target->prev->next = target->next;
        else head = target->next;
        if (target->next) target->next->prev = target->prev;
        return head;
    }
};
