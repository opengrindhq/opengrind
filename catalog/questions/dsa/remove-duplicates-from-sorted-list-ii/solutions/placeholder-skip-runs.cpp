class Solution {
public:
    ListNode* deleteDuplicates(ListNode* head) {
        ListNode dummy;
        dummy.next = head;
        ListNode* prev = &dummy;
        ListNode* node = head;
        while (node != nullptr) {
            if (node->next != nullptr && node->next->val == node->val) {
                // Step past the whole run of equal values, so none of its copies is kept.
                int value = node->val;
                while (node != nullptr && node->val == value) {
                    node = node->next;
                }
                prev->next = node;
            } else {
                prev = node;
                node = node->next;
            }
        }
        return dummy.next;
    }
};
