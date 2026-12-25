class Solution {
public:
    ListNode* removeZeroSumSublists(ListNode* head) {
        ListNode* dummy = new ListNode(0, head);
        bool changed = true;
        while (changed) {
            changed = false;
            ListNode* node = dummy;
            while (node != nullptr && !changed) {
                long long total = 0;
                ListNode* probe = node->next;
                while (probe != nullptr) {
                    total += probe->val;
                    if (total == 0) {
                        node->next = probe->next;
                        changed = true;
                        break;
                    }
                    probe = probe->next;
                }
                node = node->next;
            }
        }
        return dummy->next;
    }
};
