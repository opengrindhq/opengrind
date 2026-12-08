class Solution {
    public ListNode[] splitListToParts(ListNode head, int k) {
        int length = 0;
        for (ListNode node = head; node != null; node = node.next) {
            length++;
        }
        int base = length / k;
        int extra = length % k;
        ListNode[] parts = new ListNode[k];
        ListNode node = head;
        for (int i = 0; i < k; i++) {
            int size = base + (i < extra ? 1 : 0);
            if (size == 0) {
                continue;
            }
            ListNode part = node;
            for (int step = 0; step < size - 1; step++) {
                node = node.next;
            }
            // Cut the list after this part's last node and continue from the next one.
            ListNode following = node.next;
            node.next = null;
            node = following;
            parts[i] = part;
        }
        return parts;
    }
}
