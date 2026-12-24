#include <vector>
using namespace std;

class Solution {
public:
    vector<ListNode*> splitListToParts(ListNode* head, int k) {
        vector<ListNode*> parts;
        ListNode* node = head;
        for (int i = 0; i < k; i++) {
            // Count what is left, then take its rounded-up share over the parts still to cut.
            int remaining = 0;
            for (ListNode* probe = node; probe != nullptr; probe = probe->next) {
                remaining++;
            }
            int size = (remaining + k - i - 1) / (k - i);
            if (size == 0) {
                parts.push_back(nullptr);
                continue;
            }
            ListNode* part = node;
            for (int step = 0; step < size - 1; step++) {
                node = node->next;
            }
            ListNode* following = node->next;
            node->next = nullptr;
            node = following;
            parts.push_back(part);
        }
        return parts;
    }
};
