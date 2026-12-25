#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    ListNode* removeNodes(ListNode* head) {
        // Copy the values into an array, so any of them can be looked at.
        vector<int> values;
        ListNode* node = head;
        while (node != nullptr) {
            values.push_back(node->val);
            node = node->next;
        }
        // For each value, find the largest value after it. 0 means there is none.
        vector<int> kept;
        int n = values.size();
        for (int i = 0; i < n; i++) {
            int value = values[i];
            int largestAfter = 0;
            for (int later = i + 1; later < n; later++) {
                largestAfter = max(largestAfter, values[later]);
            }
            if (value >= largestAfter) {
                kept.push_back(value);
            }
        }
        // Build a new list from the kept values.
        ListNode dummy(0);
        ListNode* tail = &dummy;
        for (int value : kept) {
            tail->next = new ListNode(value);
            tail = tail->next;
        }
        return dummy.next;
    }
};
