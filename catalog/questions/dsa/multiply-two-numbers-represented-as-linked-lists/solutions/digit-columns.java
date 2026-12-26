class Solution {
    public ListNode multiplyLists(ListNode first, ListNode second) {
        List<Integer> a = new ArrayList<>();
        List<Integer> b = new ArrayList<>();
        for (ListNode node = first; node != null; node = node.next) a.add(node.val);
        for (ListNode node = second; node != null; node = node.next) b.add(node.val);
        int n = a.size(), m = b.size();
        int[] columns = new int[n + m];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < m; j++) {
                int p = n - 1 - i, q = m - 1 - j;
                int place = p + q;
                int product = a.get(i) * b.get(j);
                columns[place] += product;
            }
        int[] digits = new int[n + m];
        int carry = 0;
        for (int k = 0; k < n + m; k++) {
            int total = columns[k] + carry;
            digits[k] = total % 10;
            carry = total / 10;
        }
        int top = n + m - 1;
        while (top > 0 && digits[top] == 0) top--;
        ListNode head = null;
        for (int k = 0; k <= top; k++) head = new ListNode(digits[k], head);
        return head;
    }
}
