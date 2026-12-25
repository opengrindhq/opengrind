class Solution {
    // Turn every link round, so the last node comes first.
    ListNode* turnRound(ListNode* head) {
        ListNode* turned = nullptr;
        ListNode* node = head;
        while (node != nullptr) {
            ListNode* following = node->next;
            node->next = turned;
            turned = node;
            node = following;
        }
        return turned;
    }

public:
    ListNode* removeNodes(ListNode* head) {
        // Walk back from the last node. largest is the largest value after node, 0 when there is none.
        ListNode* kept = nullptr;
        int largest = 0;
        ListNode* node = turnRound(head);
        while (node != nullptr) {
            ListNode* following = node->next;
            if (node->val >= largest) {
                largest = node->val;
                // Put the node at the front of the kept list.
                node->next = kept;
                kept = node;
            }
            node = following;
        }
        return kept;
    }
};
