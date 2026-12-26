class Solution {
public:
    ListNode* insertGreatestCommonDivisors(ListNode* head) {
        if (head->next == nullptr) return head;  // no pair, so no gap to fill
        ListNode* node = head;
        while (node->next != nullptr) {
            ListNode* nxt = node->next;
            // 1 divides everything, so the loop always stops on a common divisor.
            int piece = min(node->val, nxt->val);
            for (; piece > 0; piece--) {
                int over1 = node->val % piece;
                int over2 = nxt->val % piece;
                if (over1 == 0 && over2 == 0) break;
            }
            ListNode* middle = new ListNode(piece, nxt);
            node->next = middle;
            node = nxt;  // past the new node, to the next original one
        }
        return head;
    }
};
