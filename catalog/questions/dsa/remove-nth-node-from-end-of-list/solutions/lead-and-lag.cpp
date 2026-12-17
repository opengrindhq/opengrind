class Solution {
public:
    ListNode* removeNthFromEnd(ListNode* head, int n) {
        ListNode* dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
        ListNode* lag = dummy;
        ListNode* lead = dummy;
        for (int gap = 1; gap <= n + 1; gap++) { // gap is how many links lead is ahead of lag
            lead = lead->next;
        }
        while (lead != nullptr) { // both move, so the gap stays the same
            lag = lag->next;
            lead = lead->next;
        }
        lag->next = lag->next->next;
        return dummy->next;
    }
};
