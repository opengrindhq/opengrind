class Solution {
public:
    ListNode* swapPairs(ListNode* head) {
        ListNode dummy;
        dummy.next = head;
        ListNode* front = &dummy;
        while (front->next != nullptr && front->next->next != nullptr) {
            ListNode* first = front->next;
            ListNode* second = first->next;
            first->next = second->next;
            second->next = first;
            front->next = second;
            front = first;
        }
        return dummy.next;
    }
};
