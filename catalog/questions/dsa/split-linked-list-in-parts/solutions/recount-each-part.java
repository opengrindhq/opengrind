class Solution {
    public ListNode[] splitListToParts(ListNode head, int k) {
        ListNode[] parts = new ListNode[k];
        ListNode node = head;
        for (int i = 0; i < k; i++) {
            // Count what is left, then take its rounded-up share over the parts still to cut.
            int remaining = 0;
            for (ListNode probe = node; probe != null; probe = probe.next) {
                remaining++;
            }
            int size = (remaining + k - i - 1) / (k - i);
            if (size == 0) {
                continue;
            }
            ListNode part = node;
            for (int step = 0; step < size - 1; step++) {
                node = node.next;
            }
            ListNode following = node.next;
            node.next = null;
            node = following;
            parts[i] = part;
        }
        return parts;
    }
}
