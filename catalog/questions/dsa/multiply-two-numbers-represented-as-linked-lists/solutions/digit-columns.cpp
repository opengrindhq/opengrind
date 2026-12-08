class Solution {
public:
    ListNode* multiplyLists(ListNode* first, ListNode* second) {
        vector<int> a, b;
        for (ListNode* node = first; node; node = node->next) a.push_back(node->val);
        for (ListNode* node = second; node; node = node->next) b.push_back(node->val);
        int n = a.size(), m = b.size();
        vector<int> cells(n + m, 0);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                cells[(n - 1 - i) + (m - 1 - j)] += a[i] * b[j];
        int carry = 0;
        for (int place = 0; place < n + m; place++) {
            int total = cells[place] + carry;
            cells[place] = total % 10;
            carry = total / 10;
        }
        int top = n + m - 1;
        while (top > 0 && cells[top] == 0) top--;
        ListNode* head = nullptr;
        for (int place = 0; place <= top; place++) {
            ListNode* node = new ListNode(cells[place]);
            node->next = head;
            head = node;
        }
        return head;
    }
};
