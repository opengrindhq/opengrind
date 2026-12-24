#include <algorithm>
using namespace std;

class Solution {
public:
    int pairSum(ListNode* head) {
        int n = 0;
        for (ListNode* node = head; node; node = node->next) {
            n++;
        }
        int best = 0;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i; // the twin of node i
            int pair = valueAt(head, i) + valueAt(head, j); // two walks, both from the head
            best = max(best, pair);
        }
        return best;
    }

private:
    int valueAt(ListNode* head, int k) {
        ListNode* node = head;
        for (int step = 0; step < k; step++) {
            node = node->next;
        }
        return node->val;
    }
};
