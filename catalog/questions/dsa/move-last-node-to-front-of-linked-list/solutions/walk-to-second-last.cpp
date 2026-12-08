class Solution {
public:
    ListNode* moveLastToFront(ListNode* head) {
        if (!head || !head->next) return head;
        ListNode* prev = head;
        while (prev->next->next) prev = prev->next;
        ListNode* last = prev->next;
        prev->next = nullptr;
        last->next = head;
        return last;
    }
};
