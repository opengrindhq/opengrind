class Solution {
public:
    int searchList(ListNode* head, int k) {
        int length = 0;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            length++;
        }

        for (int position = 0; position < length; position++) {
            ListNode* node = head;
            for (int link = 0; link < position; link++) {
                node = node->next;
            }
            if (node->val == k) {
                return 1;
            }
        }
        return 0;
    }
};
