#include <vector>
using namespace std;

class Solution {
public:
    ListNode* commonOddThenEven(ListNode* list1, ListNode* list2) {
        vector<int> kept;
        ListNode* a = list1;
        ListNode* b = list2;
        while (a && b) {
            if (a->val == b->val) {
                kept.push_back(a->val);
                a = a->next;
                b = b->next;
            } else if (a->val < b->val) {
                a = a->next;
            } else {
                b = b->next;
            }
        }
        ListNode* dummy = new ListNode(0);
        ListNode* tail = dummy;
        for (int want = 1; want >= 0; want--) {
            for (int v : kept) {
                if (v % 2 == want) {
                    tail->next = new ListNode(v);
                    tail = tail->next;
                }
            }
        }
        return dummy->next;
    }
};
