class Solution {
public:
    ListNode* removeNthFromEnd(ListNode* head, int n) {
        ListNode* dummy = new ListNode(0);
        dummy->next = head;
        ListNode* lead = dummy;
        ListNode* lag = dummy;
        for (int i = 0; i <= n; i++) {
            lead = lead->next;
        }
        while (lead != nullptr) {
            lead = lead->next;
            lag = lag->next;
        }
        lag->next = lag->next->next;
        return dummy->next;
    }
};
