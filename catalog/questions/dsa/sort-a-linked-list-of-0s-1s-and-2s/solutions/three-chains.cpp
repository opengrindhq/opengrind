class Solution {
public:
    ListNode* sortListByValue(ListNode* head) {
        ListNode* heads[3] = {nullptr, nullptr, nullptr};
        ListNode* tails[3] = {nullptr, nullptr, nullptr};
        ListNode* node = head;
        while (node) {
            ListNode* following = node->next;
            node->next = nullptr;
            int v = node->val;
            if (!tails[v]) heads[v] = node;
            else tails[v]->next = node;
            tails[v] = node;
            node = following;
        }
        ListNode* outHead = nullptr;
        ListNode* outTail = nullptr;
        for (int v = 0; v < 3; v++) {
            if (!heads[v]) continue;
            if (!outTail) outHead = heads[v];
            else outTail->next = heads[v];
            outTail = tails[v];
        }
        return outHead;
    }
};
