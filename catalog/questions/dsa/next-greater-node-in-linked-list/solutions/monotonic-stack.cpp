#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextLargerNodes(ListNode* head) {
        vector<int> values = readValues(head);
        int n = values.size();
        vector<int> answer(n, 0);
        // Positions still waiting for a larger value. Their values never rise from bottom to top.
        vector<int> waiting;
        for (int i = 0; i < n; i++) {
            int v = values[i];
            while (!waiting.empty() && values[waiting.back()] < v) {
                int j = waiting.back();
                waiting.pop_back();
                answer[j] = v;
            }
            waiting.push_back(i);
        }
        return answer;
    }

private:
    vector<int> readValues(ListNode* head) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        return values;
    }
};
