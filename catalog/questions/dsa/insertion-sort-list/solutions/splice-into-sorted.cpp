class Solution {
public:
    ListNode* insertionSortList(ListNode* head) {
        ListNode* dummy = new ListNode(0, nullptr);
        ListNode* cur = head;
        while (cur != nullptr) {
            ListNode* next = cur->next;
            ListNode* prev = dummy;
            while (prev->next != nullptr && prev->next->val < cur->val) {
                prev = prev->next;
            }
            cur->next = prev->next;
            prev->next = cur;
            cur = next;
        }
        ListNode* result = dummy->next;
        delete dummy;
        return result;
    }
};
