class Solution {
public:
    ListNode* sortList(ListNode* head) {
        ListNode dummy(0, nullptr);
        ListNode* node = head;
        while (node != nullptr) {
            ListNode* following = node->next;
            ListNode* previous = &dummy;
            while (previous->next != nullptr && previous->next->val <= node->val) {
                previous = previous->next;
            }
            node->next = previous->next;
            previous->next = node;
            node = following;
        }
        return dummy.next;
    }
};
