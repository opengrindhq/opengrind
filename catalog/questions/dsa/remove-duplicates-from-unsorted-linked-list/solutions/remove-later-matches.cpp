class Solution {
public:
    ListNode* removeDuplicates(ListNode* head) {
        for (ListNode* cur = head; cur != nullptr; cur = cur->next) {
            ListNode* prev = cur;
            for (ListNode* run = cur->next; run != nullptr; run = run->next) {
                if (run->val == cur->val) {
                    prev->next = run->next;
                } else {
                    prev = run;
                }
            }
        }
        return head;
    }
};
