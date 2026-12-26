class Solution {
    public ListNode deleteNodes(ListNode head, int m, int n) {
        List<Integer> kept = new ArrayList<>();
        ListNode node = head;
        while (node != null) {
            for (int i = 0; i < m && node != null; i++) {
                kept.add(node.val);
                node = node.next;
            }
            for (int i = 0; i < n && node != null; i++) {
                node = node.next;
            }
        }
        ListNode dummy = new ListNode();
        ListNode tail = dummy;
        for (int value : kept) {
            tail.next = new ListNode(value);
            tail = tail.next;
        }
        return dummy.next;
    }
}
