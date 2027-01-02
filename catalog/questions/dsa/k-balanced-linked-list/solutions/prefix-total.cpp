class Solution {
public:
    bool isKBalanced(ListNode* head, int k) {
        long long total = 0;
        for (ListNode* node = head; node; node = node->next) total += node->val;
        long long before = 0;
        for (ListNode* node = head; node; node = node->next) {
            // before, this node's value and after always add up to total.
            long long after = total - before - node->val;
            long long gap = before > after ? before - after : after - before;
            if (gap > k) return false;
            before += node->val;
        }
        return true;
    }
};
