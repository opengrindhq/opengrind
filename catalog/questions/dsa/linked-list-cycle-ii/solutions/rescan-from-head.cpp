class Solution {
public:
    ListNode* detectCycle(ListNode* head) {
        ListNode* node = head;
        int steps = 0;
        while (node) {
            ListNode* probe = head;
            for (int i = 0; i < steps; i++) {
                if (probe == node) return node;
                probe = probe->next;
            }
            node = node->next;
            steps++;
        }
        return nullptr;
    }
};
