class Solution {
public:
    ListNode* deleteNodes(ListNode* head, int m, int n) {
        ListNode* node = head;
        while (node) {
            // Walk to the last of the next m nodes to keep.
            int kept = 1;
            while (kept < m && node->next) {
                node = node->next;
                kept++;
            }
            // Link that node past the next n nodes. The next round starts where the link lands.
            ListNode* cut = node->next;
            for (int i = 0; i < n && cut; i++) {
                cut = cut->next;
            }
            node->next = cut;
            node = cut;
        }
        return head;
    }
};
