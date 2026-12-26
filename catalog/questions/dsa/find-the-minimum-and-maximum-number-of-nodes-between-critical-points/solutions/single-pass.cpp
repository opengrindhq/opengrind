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
        int maxGap = -1;
        ListNode* prev = head;
        ListNode* cur = head->next;
        int index = 1;
        while (cur->next != nullptr) {
            ListNode* nxt = cur->next;
            bool peak = cur->val > prev->val && cur->val > nxt->val;
            bool valley = cur->val < prev->val && cur->val < nxt->val;
            if (peak || valley) {
                if (first == -1) {
                    first = index;
                } else {
                    int gap = index - last;
                    minGap = min(minGap, gap);
                    maxGap = index - first;
                }
                last = index;
            }
            prev = cur;
            cur = nxt;
            index++;
        }
        if (first == -1 || first == last) return {-1, -1};
        return {minGap, maxGap};
    }
};
