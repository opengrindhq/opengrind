#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> greatestToRight(ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node; node = node->next) values.push_back(node->val);
        vector<int> result(values.size(), -1);
        int running = -1;
        for (int i = (int)values.size() - 1; i >= 0; i--) {
            result[i] = running;
            running = max(running, values[i]);
        }
        return result;
    }
};
