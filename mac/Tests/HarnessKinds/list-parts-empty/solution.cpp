class Solution {
public:
    vector<ListNode*> splitParts(ListNode* head, int k) {
        int n = 0;
        for (ListNode* node = head; node; node = node->next) n++;
        int size = n / k, extra = n % k;
        vector<ListNode*> parts;
        ListNode* node = head;
        for (int i = 0; i < k; i++) {
            int length = size + (i < extra ? 1 : 0);
            parts.push_back(length ? node : nullptr);
            for (int j = 0; j < length - 1; j++) node = node->next;
            if (length) {
                ListNode* next = node->next;
                node->next = nullptr;
                node = next;
            }
        }
        return parts;
    }
};
