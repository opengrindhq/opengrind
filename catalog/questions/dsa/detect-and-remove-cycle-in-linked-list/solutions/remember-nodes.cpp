#include <unordered_set>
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
        unordered_set<ListNode*> seen;
        ListNode* tail = nullptr;  // the node passed just before this one
        ListNode* node = head;
        while (node) {
            if (seen.count(node)) {
                tail->next = nullptr;  // tail's link led back to a node already passed
                break;
            }
            seen.insert(node);
            tail = node;
            node = node->next;
        }
        vector<int> result;
        ListNode* read = head;
        for (int i = 0; i < n; i++) {
            result.push_back(read->val);
            read = read->next;
        }
        return result;
    }
};
