#include <unordered_map>
using namespace std;

class Solution {
public:
    ListNode* deleteDuplicates(ListNode* head) {
        unordered_map<int, int> counts;
        ListNode* node = head;
        while (node != nullptr) {
            counts[node->val]++;
            node = node->next;
        }

        ListNode dummy;
        dummy.next = head;
        ListNode* prev = &dummy;
        node = head;
        while (node != nullptr) {
            int count = counts[node->val];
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
