class Solution {
public:
    ListNode* reverseBetween(ListNode* head, int left, int right) {
        ListNode* dummy = new ListNode(0);
        dummy->next = head;
        ListNode* before = dummy;
        for (int i = 1; i < left; i++) {
            before = before->next;
        }
        ListNode* current = before->next;
        // Pull each node after the range's first node to the front of the range, one at a time.
        int lifts = right - left;
        for (int i = 0; i < lifts; i++) {
            ListNode* following = current->next;
            current->next = following->next;
            following->next = before->next;
            before->next = following;
        }
        return dummy->next;
    }
};
