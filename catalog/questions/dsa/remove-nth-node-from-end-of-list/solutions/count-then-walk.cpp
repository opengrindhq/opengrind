class Solution {
public:
    ListNode* removeNthFromEnd(ListNode* head, int n) {
        ListNode* dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
        int length = 0;
        ListNode* cur = head;
        while (cur != nullptr) {
            length++;
            cur = cur->next;
        }
        int steps = length - n; // from dummy, this many links lead to the node before the target
        ListNode* before = dummy;
        for (int step = 1; step <= steps; step++) {
            before = before->next;
        }
        before->next = before->next->next;
        return dummy->next;
    }
};
