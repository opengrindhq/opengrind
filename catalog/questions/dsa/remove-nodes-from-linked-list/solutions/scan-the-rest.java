class Solution {
    public ListNode removeNodes(ListNode head) {
        // Copy the values into an array, so any of them can be looked at.
        List<Integer> values = new ArrayList<>();
        ListNode node = head;
        while (node != null) {
            values.add(node.val);
            node = node.next;
        }
        // For each value, find the largest value after it. 0 means there is none.
        List<Integer> kept = new ArrayList<>();
        for (int i = 0; i < values.size(); i++) {
            int value = values.get(i);
            int largestAfter = 0;
            for (int later = i + 1; later < values.size(); later++) {
                largestAfter = Math.max(largestAfter, values.get(later));
            }
            if (value >= largestAfter) {
                kept.add(value);
            }
        }
        // Build a new list from the kept values.
        ListNode dummy = new ListNode(0);
        ListNode tail = dummy;
        for (int value : kept) {
            tail.next = new ListNode(value);
            tail = tail.next;
        }
        return dummy.next;
    }
}
