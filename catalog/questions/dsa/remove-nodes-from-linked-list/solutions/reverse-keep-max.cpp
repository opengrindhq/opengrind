class Solution {
public:
    ListNode* removeNodes(ListNode* head) {
        // Turn every link round, so the walk can start at the last node.
        ListNode* turned = nullptr;
        ListNode* node = head;
        while (node != nullptr) {
            ListNode* following = node->next;
            node->next = turned;
            turned = node;
            node = following;
        }
        // Walk back from the last node. largest is the largest value after node, 0 when there is none.
        ListNode* kept = nullptr;
        int largest = 0;
        node = turned;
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
