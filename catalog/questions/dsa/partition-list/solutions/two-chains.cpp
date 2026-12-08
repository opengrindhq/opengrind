class Solution {
public:
    ListNode* partition(ListNode* head, int x) {
        ListNode* smallHead = nullptr;
        ListNode* smallTail = nullptr;
        ListNode* largeHead = nullptr;
        ListNode* largeTail = nullptr;
        ListNode* node = head;
        while (node != nullptr) {
            ListNode* nxt = node->next;
            if (node->val < x) {
                if (smallTail == nullptr) smallHead = node;
                else smallTail->next = node;
                smallTail = node;
            } else {
                if (largeTail == nullptr) largeHead = node;
                else largeTail->next = node;
                largeTail = node;
            }
            node = nxt;
        }
        // The last node of the large chain must not point back into the small chain.
        if (largeTail != nullptr) largeTail->next = nullptr;
        if (smallTail == nullptr) return largeHead;
        smallTail->next = largeHead;
        return smallHead;
    }
};
