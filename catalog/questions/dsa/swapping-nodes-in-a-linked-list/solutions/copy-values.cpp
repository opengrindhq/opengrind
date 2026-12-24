#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    ListNode* swapNodes(ListNode* head, int k) {
        ListNode* node = head;
        vector<int> values;
        while (node != nullptr) {
            values.push_back(node->val);
            node = node->next;
        }
        int front = k - 1;
        int back = (int)values.size() - k;
        swap(values[front], values[back]);
        node = head;
        for (int value : values) {
            node->val = value;
            node = node->next;
        }
        return head;
    }
};
