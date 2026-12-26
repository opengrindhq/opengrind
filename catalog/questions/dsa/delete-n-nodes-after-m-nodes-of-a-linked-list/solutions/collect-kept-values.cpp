class Solution {
public:
    ListNode* deleteNodes(ListNode* head, int m, int n) {
        vector<int> kept;
        ListNode* node = head;
        while (node) {
            for (int i = 0; i < m && node; i++) {
                kept.push_back(node->val);
                node = node->next;
            }
            for (int i = 0; i < n && node; i++) {
                node = node->next;
            }
        }
        ListNode* dummy = new ListNode();
        ListNode* tail = dummy;
        for (int value : kept) {
            tail->next = new ListNode(value);
            tail = tail->next;
        }
        return dummy->next;
    }
};
