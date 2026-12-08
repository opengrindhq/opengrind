class Solution {
    public ListNode[] splitParts(ListNode head, int k) {
        int n = 0;
        for (ListNode node = head; node != null; node = node.next) n++;
        int size = n / k, extra = n % k;
        ListNode[] parts = new ListNode[k];
        ListNode node = head;
        for (int i = 0; i < k; i++) {
            int length = size + (i < extra ? 1 : 0);
            parts[i] = length > 0 ? node : null;
            for (int j = 0; j < length - 1; j++) node = node.next;
            if (length > 0) {
                ListNode next = node.next;
                node.next = null;
                node = next;
            }
        }
        return parts;
    }
}
