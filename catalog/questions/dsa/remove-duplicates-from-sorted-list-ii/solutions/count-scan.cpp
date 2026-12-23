#include <vector>
using namespace std;

class Solution {
public:
    ListNode* deleteDuplicates(ListNode* head) {
        vector<int> values;
        ListNode* node = head;
        while (node != nullptr) {
            values.push_back(node->val);
            node = node->next;
        }

        ListNode dummy;
        dummy.next = head;
        ListNode* prev = &dummy;
        node = head;
        while (node != nullptr) {
            int count = 0; // reads the whole list again
            for (int value : values) {
                if (value == node->val) count++;
            }
            if (count > 1) {
                prev->next = node->next;
            } else {
                prev = node;
            }
            node = node->next;
        }
        return dummy.next;
    }
};
