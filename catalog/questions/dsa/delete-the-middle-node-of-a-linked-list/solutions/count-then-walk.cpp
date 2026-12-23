class Solution {
public:
    ListNode* deleteMiddle(ListNode* head) {
        int size = 0;
        ListNode* node = head;
        while (node != nullptr) {
            size++;
            node = node->next;
        }
        int middle = size / 2;
        if (middle == 0) { // one node: the middle is the head itself
            return head->next;
        }
        int steps = middle - 1; // from head, this many links lead to the node before the middle
        ListNode* prev = head;
        for (int step = 1; step <= steps; step++) {
            prev = prev->next;
        }
        prev->next = prev->next->next;
        return head;
    }
};
