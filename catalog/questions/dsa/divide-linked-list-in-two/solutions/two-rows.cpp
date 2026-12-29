#include <vector>
using namespace std;

class Solution {
public:
    vector<ListNode*> splitAlternating(ListNode* head) {
        vector<ListNode*> first, second;
        ListNode* node = head;
        int place = 1;
        while (node) {
            if (place % 2 == 1) first.push_back(node);
            else second.push_back(node);
            node = node->next;
            place++;
        }
        for (vector<ListNode*>* row : {&first, &second}) {
            for (size_t i = 0; i + 1 < row->size(); i++) (*row)[i]->next = (*row)[i + 1];
            if (!row->empty()) row->back()->next = nullptr;
        }
        return {first.empty() ? nullptr : first[0], second.empty() ? nullptr : second[0]};
    }
};
