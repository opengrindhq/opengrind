class Solution {
public:
    ListNode* middleNode(ListNode* head) {
        int count = 0;
        ListNode* node = head;
        while (node != nullptr) {
            count++;
            node = node->next;
        }
        int steps = count / 2; // from the head, this many links lead to the middle
        node = head;
        for (int step = 1; step <= steps; step++) {
            node = node->next;
        }
        return node;
    }
};
