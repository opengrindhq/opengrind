#include <vector>
using namespace std;

class Solution {
public:
    int countNodes(ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        return values.size();
    }
};
