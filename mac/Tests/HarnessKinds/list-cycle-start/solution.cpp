class Solution {
public:
    ListNode* cycleStart(ListNode* head) {
        unordered_set<ListNode*> seen;
        ListNode* n = head;
        while (n && !seen.count(n)) {
            seen.insert(n);
            n = n->next;
        }
        return n;
    }
};
