class Solution {
public:
    ListNode* mergeInBetween(ListNode* list1, int a, int b, ListNode* list2) {
        // The node before the gap, at position a - 1.
        int lead = a - 1;
        ListNode* before = list1;
        for (int step = 1; step <= lead; step++) before = before->next;
        // The first node kept after the gap, at position b + 1.
        int across = b - a + 2;
        ListNode* after = before;
        for (int step = 1; step <= across; step++) after = after->next;
        ListNode* last = list2;
        while (last->next) last = last->next;
        before->next = list2;
        last->next = after;
        return list1;
    }
};
