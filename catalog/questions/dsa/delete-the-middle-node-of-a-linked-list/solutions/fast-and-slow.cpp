class Solution {
public:
    ListNode* deleteMiddle(ListNode* head) {
        ListNode* prev = nullptr; // the node just before slow
        ListNode* fast = head;
        ListNode* slow = head;
        while (fast != nullptr && fast->next != nullptr) {
            fast = fast->next->next;
            prev = slow;
            slow = slow->next;
        }
        if (prev == nullptr) { // one node: the middle is the head itself
            return head->next;
        }
        prev->next = slow->next;
        return head;
    }
};
