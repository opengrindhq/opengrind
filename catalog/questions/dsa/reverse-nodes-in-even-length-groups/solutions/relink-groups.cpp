class Solution {
public:
    ListNode* reverseEvenLengthGroups(ListNode* head) {
        ListNode* dummy = new ListNode(0, head);
        ListNode* prev = dummy;
        int size = 1;
        while (prev->next != nullptr) {
            ListNode* first = prev->next;
            ListNode* last = prev;
            int count = 0;
            while (count < size && last->next != nullptr) {
                last = last->next;
                count++;
            }
            ListNode* after = last->next;
            if (count % 2 == 0) {
                // Reverse the group in place, then hook it back in front of the rest of the list.
                ListNode* newHead = after;
                ListNode* cur = first;
                for (int i = 0; i < count; i++) {
                    ListNode* nxt = cur->next;
                    cur->next = newHead;
                    newHead = cur;
                    cur = nxt;
                }
                prev->next = newHead;
                prev = first;
            } else {
                prev = last;
            }
            size++;
        }
        return dummy->next;
    }
};
