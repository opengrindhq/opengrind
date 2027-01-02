#include <vector>
using namespace std;

class Solution {
public:
    bool isKBalanced(ListNode* head, int k) {
        vector<int> values;
        for (ListNode* node = head; node; node = node->next) values.push_back(node->val);
        int n = values.size();
        for (int i = 0; i < n; i++) {
            // values[i] itself is in neither sum.
            long long before = 0;
            for (int j = 0; j < i; j++) before += values[j];
            long long after = 0;
            for (int j = i + 1; j < n; j++) after += values[j];
            long long gap = before > after ? before - after : after - before;
            if (gap > k) return false;
        }
        return true;
    }
};
