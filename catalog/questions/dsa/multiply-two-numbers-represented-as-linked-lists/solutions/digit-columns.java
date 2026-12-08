class Solution {
    public ListNode multiplyLists(ListNode first, ListNode second) {
        List<Integer> a = new ArrayList<>();
        List<Integer> b = new ArrayList<>();
        for (ListNode node = first; node != null; node = node.next) a.add(node.val);
        for (ListNode node = second; node != null; node = node.next) b.add(node.val);
        int n = a.size(), m = b.size();
        int[] cells = new int[n + m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++)
                cells[(n - 1 - i) + (m - 1 - j)] += a.get(i) * b.get(j);
        int carry = 0;
        for (int place = 0; place < n + m; place++) {
            int total = cells[place] + carry;
            cells[place] = total % 10;
            carry = total / 10;
        }
        int top = n + m - 1;
        while (top > 0 && cells[top] == 0) top--;
        ListNode head = null;
        for (int place = 0; place <= top; place++) head = new ListNode(cells[place], head);
        return head;
    }
}
