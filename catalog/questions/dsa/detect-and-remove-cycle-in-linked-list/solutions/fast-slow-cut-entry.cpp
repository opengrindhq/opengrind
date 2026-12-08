#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeCycle(vector<int>& values, int pos) {
        int n = values.size();
        vector<ListNode*> nodes;
        for (int v : values) nodes.push_back(new ListNode(v));
        for (int i = 0; i + 1 < n; i++) nodes[i]->next = nodes[i + 1];
        if (pos >= 0) nodes[n - 1]->next = nodes[pos];
        ListNode* head = nodes[0];
        ListNode* slow = head;
        ListNode* fast = head;
        while (fast && fast->next) {
            slow = slow->next;
            fast = fast->next->next;
            if (slow == fast) {
                ListNode* entry = head;
                ListNode* meet = slow;
                while (entry != meet) {
                    entry = entry->next;
                    meet = meet->next;
                }
                ListNode* tail = entry;
                while (tail->next != entry) tail = tail->next;
                tail->next = nullptr;
                break;
            }
        }
        vector<int> result;
        ListNode* node = head;
        for (int i = 0; i < n; i++) {
            result.push_back(node->val);
            node = node->next;
        }
        return result;
    }
};
