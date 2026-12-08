class Solution {
public:
    void deleteNode(ListNode* node) {
        ListNode* following = node->next;
        node->val = following->val;
        node->next = following->next;
    }
};
