class Solution {
public:
    ListNode* deleteMaxNode(ListNode* head) {
        int largest = head->val;
        ListNode* node = head;
        while (node != nullptr) {
            largest = max(largest, node->val);
            node = node->next;
        }
        if (head->val == largest) {
            return head->next;
        }
        ListNode* prev = head;
        while (prev->next->val != largest) {
            prev = prev->next;
        }
        prev->next = prev->next->next;
        return head;
    }
};
