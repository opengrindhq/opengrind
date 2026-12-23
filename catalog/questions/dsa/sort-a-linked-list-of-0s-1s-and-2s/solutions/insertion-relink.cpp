class Solution {
public:
    ListNode* sortListByValue(ListNode* head) {
        ListNode* sortedHead = nullptr;
        ListNode* node = head;
        while (node) {
            ListNode* following = node->next;
            if (!sortedHead || node->val < sortedHead->val) {
                node->next = sortedHead;
                sortedHead = node;
            } else {
                ListNode* cur = sortedHead;
                while (cur->next && cur->next->val <= node->val) cur = cur->next;
                node->next = cur->next;
                cur->next = node;
            }
            node = following;
        }
        return sortedHead;
    }
};
