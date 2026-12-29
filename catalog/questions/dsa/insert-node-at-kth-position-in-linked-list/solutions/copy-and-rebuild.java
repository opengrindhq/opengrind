class Solution {
    public ListNode insertAtK(ListNode head, int value, int k) {
        List<Integer> values = new ArrayList<>();
        ListNode cur = head;
        while (cur != null) {
            values.add(cur.val);
            cur = cur.next;
        }
        values.add(k, value);
        ListNode rebuilt = null;
        for (int i = values.size() - 1; i >= 0; i--) {
            ListNode node = new ListNode(values.get(i));
            node.next = rebuilt;
            rebuilt = node;
        }
        return rebuilt;
    }
}
