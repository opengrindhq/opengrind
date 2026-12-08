class Solution {
public:
    int searchList(ListNode* head, int k) {
        for (ListNode* node = head; node != nullptr; node = node->next) {
            if (node->val == k) {
                return 1;
            }
        }
        return 0;
    }
};
