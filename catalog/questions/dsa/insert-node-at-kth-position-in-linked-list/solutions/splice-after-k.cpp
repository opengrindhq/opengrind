class Solution {
public:
    ListNode* insertAtK(ListNode* head, int value, int k) {
        ListNode* dummy = new ListNode(0);
        dummy->next = head;
        ListNode* prev = dummy;
        for (int step = 1; step <= k; step++) prev = prev->next;
        ListNode* node = new ListNode(value);
        node->next = prev->next;
        prev->next = node;
        return dummy->next;
    }
};
