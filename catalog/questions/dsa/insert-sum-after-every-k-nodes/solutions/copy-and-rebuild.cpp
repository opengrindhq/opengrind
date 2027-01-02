class Solution {
public:
    ListNode* insertSumEveryK(ListNode* head, int k) {
        vector<int> values;
        for (ListNode* node = head; node != nullptr; node = node->next) {
            values.push_back(node->val);
        }
        int n = values.size();
        vector<int> out;
        for (int start = 0; start < n; start += k) {
            int end = min(start + k, n);  // the last group may be shorter
            int total = 0;
            for (int i = start; i < end; i++) {
                total += values[i];
                out.push_back(values[i]);
            }
            out.push_back(total);
        }
        ListNode* first = nullptr;
        for (int i = (int)out.size() - 1; i >= 0; i--) {
            first = new ListNode(out[i], first);
        }
        return first;
    }
};
