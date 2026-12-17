#include <vector>
using namespace std;

class Solution {
public:
    ListNode* mergeKLists(vector<ListNode*>& lists) {
        vector<ListNode*> pending = lists;
        if (pending.empty()) return nullptr;
        while (pending.size() > 1) {
            vector<ListNode*> merged;
            for (size_t i = 0; i < pending.size(); i += 2) {
                ListNode* left = pending[i];
                if (i + 1 < pending.size()) {
                    ListNode* right = pending[i + 1];
                    merged.push_back(mergeTwo(left, right));
                } else {
                    merged.push_back(left); // no partner this round: carry it over
                }
            }
            pending = merged;
        }
        return pending[0];
    }

private:
    ListNode* mergeTwo(ListNode* a, ListNode* b) {
        ListNode dummy(0);
        ListNode* tail = &dummy;
        while (a != nullptr && b != nullptr) {
            if (a->val <= b->val) {
                tail->next = a;
                a = a->next;
            } else {
                tail->next = b;
                b = b->next;
            }
            tail = tail->next;
        }
        tail->next = (a != nullptr) ? a : b; // one list is used up: the other is already in order
        return dummy.next;
    }
};
