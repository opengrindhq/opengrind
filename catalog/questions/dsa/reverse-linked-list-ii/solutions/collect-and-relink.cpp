class Solution {
public:
    ListNode* reverseBetween(ListNode* head, int left, int right) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        vector<int> piece(values.begin() + left - 1, values.begin() + right);
        copy(piece.rbegin(), piece.rend(), values.begin() + left - 1);
        ListNode dummy(0);
        ListNode* tail = &dummy;
        for (int value : values) {
            tail->next = new ListNode(value);
            tail = tail->next;
        }
        return dummy.next;
    }
};
