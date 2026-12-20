#include <vector>
using namespace std;

class Solution {
public:
    void reorderList(ListNode* head) {
        vector<ListNode*> nodes;
        ListNode* node = head;
        while (node) {
            nodes.push_back(node);
            node = node->next;
        }
        int i = 0, j = (int)nodes.size() - 1;
        while (i < j) {
            nodes[i]->next = nodes[j];
            i += 1;
            if (i == j) {
                break;
            }
            nodes[j]->next = nodes[i];
            j -= 1;
        }
        nodes[i]->next = nullptr;
    }
};
