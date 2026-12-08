class Solution {
public:
    ListNode* insertGreatestCommonDivisors(ListNode* head) {
        ListNode* node = head;
        while (node != nullptr && node->next != nullptr) {
            ListNode* nxt = node->next;
            int a = node->val;
            int b = nxt->val;
            while (b != 0) {
                int r = a % b;
                a = b;
                b = r;
            }
            node->next = new ListNode(a, nxt);
            node = nxt;
        }
        return head;
    }
};
