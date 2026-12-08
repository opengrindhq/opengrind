class Solution {
public:
    bool isKBalanced(ListNode* head, int k) {
        long long total = 0;
        for (ListNode* node = head; node; node = node->next) total += node->val;
        long long prefix = 0;
        for (ListNode* node = head; node; node = node->next) {
            long long diff = 2 * prefix + node->val - total;
            if (diff < 0) diff = -diff;
            if (diff > k) return false;
            prefix += node->val;
        }
        return true;
    }
};
