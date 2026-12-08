class Solution {
public:
    ListNode* plusOne(ListNode* head) {
        ListNode* dummy = new ListNode(0, head);
        ListNode* lastNotNine = dummy;
        for (ListNode* node = dummy; node != nullptr; node = node->next) {
            if (node->val != 9) lastNotNine = node;
        }
        lastNotNine->val += 1;
        for (ListNode* node = lastNotNine->next; node != nullptr; node = node->next) {
            node->val = 0;
        }
        return dummy->val == 1 ? dummy : dummy->next;
    }
};
