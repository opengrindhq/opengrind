class Solution {
public:
    ListNode* insertSumEveryK(ListNode* head, int k) {
        ListNode* node = head;
        ListNode* last = nullptr;
        int total = 0, count = 0;
        while (node != nullptr) {
            ListNode* nxt = node->next;
            total += node->val;
            count++;
            last = node;
            if (count == k) {
                node->next = new ListNode(total, nxt);
                total = 0;
                count = 0;
            }
            node = nxt;
        }
        if (count > 0) last->next = new ListNode(total, nullptr);
        return head;
    }
};
