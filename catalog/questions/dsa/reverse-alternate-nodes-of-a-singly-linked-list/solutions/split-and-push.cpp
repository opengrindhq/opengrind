class Solution {
public:
    ListNode* reverseAlternate(ListNode* head) {
        ListNode* evenDummy = new ListNode(0);
        ListNode* evenTail = evenDummy;
        ListNode* oddHead = nullptr;
        ListNode* node = head;
        int index = 0;
        while (node != nullptr) {
            ListNode* nxt = node->next;
            if (index % 2 == 0) {
                evenTail->next = node;
                evenTail = node;
            } else {
                node->next = oddHead;
                oddHead = node;
            }
            node = nxt;
            index++;
        }
        evenTail->next = oddHead;
        return evenDummy->next;
    }
};
