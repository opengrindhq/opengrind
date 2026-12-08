class Solution {
    public int[] removeCycle(int[] values, int pos) {
        int n = values.length;
        ListNode[] nodes = new ListNode[n];
        for (int i = 0; i < n; i++) nodes[i] = new ListNode(values[i]);
        for (int i = 0; i + 1 < n; i++) nodes[i].next = nodes[i + 1];
        if (pos >= 0) nodes[n - 1].next = nodes[pos];
        ListNode head = nodes[0];
        ListNode slow = head, fast = head;
        while (fast != null && fast.next != null) {
            slow = slow.next;
            fast = fast.next.next;
            if (slow == fast) {
                ListNode entry = head, meet = slow;
                while (entry != meet) {
                    entry = entry.next;
                    meet = meet.next;
                }
                ListNode tail = entry;
                while (tail.next != entry) tail = tail.next;
                tail.next = null;
                break;
            }
        }
        int[] result = new int[n];
        ListNode node = head;
        for (int i = 0; i < n; i++) {
            result[i] = node.val;
            node = node.next;
        }
        return result;
    }
}
