class Solution {
public:
    ListNode* removeDuplicates(ListNode* head) {
        ListNode* cur = head;
        while (cur) {
            ListNode* runner = cur;
            while (runner->next) {
                if (runner->next->val == cur->val) {
                    runner->next = runner->next->next;
                } else {
                    runner = runner->next;
                }
            }
            cur = cur->next;
        }
        return head;
    }
};
