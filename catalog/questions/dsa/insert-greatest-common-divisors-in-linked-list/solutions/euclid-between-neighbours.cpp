class Solution {
public:
    ListNode* insertGreatestCommonDivisors(ListNode* head) {
        ListNode* node = head;
        while (node != nullptr && node->next != nullptr) {
            ListNode* nxt = node->next;
            int a = node->val;
            int b = nxt->val;
            while (b != 0) {
                int left = a % b;  // what stays of a after cutting b off as often as it fits
                a = b;
                b = left;
            }
            ListNode* middle = new ListNode(a, nxt);
            node->next = middle;
            node = nxt;  // past the new node, to the next original one
        }
        return head;
    }
};
