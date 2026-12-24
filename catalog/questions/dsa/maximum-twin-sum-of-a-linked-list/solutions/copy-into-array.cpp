#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int pairSum(ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node; node = node->next) {
            values.push_back(node->val);
        }
        int n = values.size();
        int best = 0;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i; // the twin of index i
            int pair = values[i] + values[j];
            best = max(best, pair);
        }
        return best;
    }
};
