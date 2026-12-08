class Solution {
public:
    ListNode* segregateOddEvenNodes(ListNode* head) {
        ListNode *oddHead = nullptr, *oddTail = nullptr;
        ListNode *evenHead = nullptr, *evenTail = nullptr;
        ListNode* node = head;
        while (node != nullptr) {
            ListNode* following = node->next;
            // Not "== 1": a negative odd value has a remainder of -1 here.
            if (node->val % 2 != 0) {
                if (oddTail == nullptr) {
                    oddHead = node;
                } else {
                    oddTail->next = node;
                }
                oddTail = node;
            } else {
                if (evenTail == nullptr) {
                    evenHead = node;
                } else {
                    evenTail->next = node;
                }
                evenTail = node;
            }
            node = following;
        }

        if (evenTail != nullptr) {
            evenTail->next = nullptr;
        }
        if (oddTail == nullptr) {
            return evenHead;
        }
        oddTail->next = evenHead;
        return oddHead;
    }
};
