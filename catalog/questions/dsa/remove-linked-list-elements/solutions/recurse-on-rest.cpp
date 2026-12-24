class Solution {
public:
    ListNode* removeElements(ListNode* head, int val) {
        if (head == nullptr) return nullptr;
        ListNode* rest = removeElements(head->next, val);
        head->next = rest;
        ListNode* result = head->val == val ? rest : head;
        return result;
    }
};
