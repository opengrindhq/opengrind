#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nodesBetweenCriticalPoints(ListNode* head) {
        int first = -1;
        int last = -1;
        int minGap = INT_MAX;
        ListNode* prev = head;
        ListNode* cur = head->next;
        int index = 1;
        while (cur->next != nullptr) {
            ListNode* nxt = cur->next;
            if ((cur->val > prev->val && cur->val > nxt->val) || (cur->val < prev->val && cur->val < nxt->val)) {
                if (first == -1) {
                    first = index;
                } else {
                    minGap = min(minGap, index - last);
                }
                last = index;
            }
            prev = cur;
            cur = nxt;
            index++;
        }
        if (first == -1 || first == last) return {-1, -1};
        return {minGap, last - first};
    }
};
