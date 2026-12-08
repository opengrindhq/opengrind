class Solution {
public:
    ListNode* mergeInBetween(ListNode* list1, int a, int b, ListNode* list2) {
        // The node before the gap, at position a - 1.
        ListNode* before = list1;
        for (int i = 0; i < a - 1; i++) before = before->next;
        // The node after the gap, at position b + 1, is kept.
        ListNode* after = before;
        for (int i = 0; i < b - a + 2; i++) after = after->next;
        ListNode* last = list2;
        while (last->next) last = last->next;
        before->next = list2;
        last->next = after;
        return list1;
    }
};
