class Solution {
public:
    ListNode* multiplyLists(ListNode* first, ListNode* second) {
        vector<int> a, b;
        for (ListNode* node = first; node; node = node->next) a.push_back(node->val);
        for (ListNode* node = second; node; node = node->next) b.push_back(node->val);
        int n = a.size(), m = b.size();
        vector<int> columns(n + m, 0);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                int p = n - 1 - i, q = m - 1 - j;
                int place = p + q;
                int product = a[i] * b[j];
                columns[place] += product;
            }
        vector<int> digits(n + m, 0);
        int carry = 0;
        for (int k = 0; k < n + m; k++) {
            int total = columns[k] + carry;
            digits[k] = total % 10;
            carry = total / 10;
        }
        int top = n + m - 1;
        while (top > 0 && digits[top] == 0) top--;
        ListNode* head = nullptr;
        for (int k = 0; k <= top; k++) {
            ListNode* node = new ListNode(digits[k]);
            node->next = head;
            head = node;
        }
        return head;
    }
};
