class Solution {
public:
    ListNode* reverseKGroup(ListNode* head, int k) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        // Stop at the last start with k values from it to the end: a short block is never turned.
        for (int start = 0; start + k <= (int)values.size(); start += k) {
            int end = start + k;
            reverse(values.begin() + start, values.begin() + end);
        }
        ListNode dummy(0);
        ListNode* tail = &dummy;
        for (int value : values) {
            tail->next = new ListNode(value);
            tail = tail->next;
        }
        return dummy.next;
    }
};
