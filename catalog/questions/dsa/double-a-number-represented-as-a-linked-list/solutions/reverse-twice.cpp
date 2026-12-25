class Solution {
public:
    ListNode* doubleIt(ListNode* head) {
        head = reverseList(head);
        int carry = 0;
        ListNode* last = nullptr;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            int digit = node->val;
            int total = 2 * digit + carry;
            node->val = total % 10;
            carry = total / 10;
            last = node;
        }
        if (carry > 0) {
            ListNode* extra = new ListNode(carry);
            last->next = extra;
        }
        return reverseList(head);
    }

private:
    ListNode* reverseList(ListNode* node) {
        ListNode* prev = nullptr;
        while (node != nullptr) {
            ListNode* next = node->next;
            node->next = prev;
            prev = node;
            node = next;
        }
        return prev;
    }
};
