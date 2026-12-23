class Solution {
    public ListNode reverseKGroup(ListNode head, int k) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        // Stop at the last start with k values from it to the end: a short block is never turned.
        for (int start = 0; start + k <= values.size(); start += k) {
            int end = start + k;
            Collections.reverse(values.subList(start, end));
        }
        ListNode dummy = new ListNode(0);
        ListNode tail = dummy;
        for (int value : values) {
            tail.next = new ListNode(value);
            tail = tail.next;
        }
        return dummy.next;
    }
}
