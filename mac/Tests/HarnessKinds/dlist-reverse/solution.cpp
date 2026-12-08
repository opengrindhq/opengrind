class Solution {
public:
    Node* reverse(Node* head) {
        Node* last = nullptr;
        while (head) {
            Node* after = head->next;
            head->next = last;
            head->prev = after;
            last = head;
            head = after;
        }
        return last;
    }
};
