class Solution {
public:
    ListNode* meet(ListNode* a, ListNode* b) {
        unordered_set<ListNode*> seen;
        for (ListNode* n = a; n; n = n->next) seen.insert(n);
        ListNode* n = b;
        while (n && !seen.count(n)) n = n->next;
        return n;
    }
};
