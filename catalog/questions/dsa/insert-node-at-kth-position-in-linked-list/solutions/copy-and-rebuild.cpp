class Solution {
public:
    ListNode* insertAtK(ListNode* head, int value, int k) {
        vector<int> values;
        ListNode* cur = head;
        while (cur != nullptr) {
            values.push_back(cur->val);
            cur = cur->next;
        }
        values.insert(values.begin() + k, value);
        ListNode* rebuilt = nullptr;
        for (int i = (int)values.size() - 1; i >= 0; i--) {
            ListNode* node = new ListNode(values[i]);
            node->next = rebuilt;
            rebuilt = node;
        }
        return rebuilt;
    }
};
