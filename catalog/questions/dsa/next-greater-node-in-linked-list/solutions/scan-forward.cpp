#include <vector>
using namespace std;

class Solution {
public:
    vector<int> nextLargerNodes(ListNode* head) {
        vector<int> values = readValues(head);
        int n = values.size();
        vector<int> answer(n, 0);
        for (int i = 0; i < n; i++) {
            int v = values[i];
            for (int j = i + 1; j < n; j++) {
                if (values[j] > v) {
                    answer[i] = values[j];
                    break;
                }
            }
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
