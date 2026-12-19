class Solution {
public:
    ListNode* mergeTwoLists(ListNode* list1, ListNode* list2) {
        vector<int> values;
        ListNode* node = list1;
        while (node != nullptr) {
            values.push_back(node->val);
            node = node->next;
        }
        node = list2;
        while (node != nullptr) {
            values.push_back(node->val);
            node = node->next;
        }
        sort(values.begin(), values.end());
        ListNode* head = nullptr;
        for (auto it = values.rbegin(); it != values.rend(); ++it) {
            int v = *it;
            head = new ListNode(v, head);
        }
        return head;
    }
};
