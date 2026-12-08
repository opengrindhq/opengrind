class Solution {
    public ListNode partition(ListNode head, int x) {
        ListNode smallHead = null, smallTail = null;
        ListNode largeHead = null, largeTail = null;
        ListNode node = head;
        while (node != null) {
            ListNode nxt = node.next;
            if (node.val < x) {
                if (smallTail == null) smallHead = node;
                else smallTail.next = node;
                smallTail = node;
            } else {
                if (largeTail == null) largeHead = node;
                else largeTail.next = node;
                largeTail = node;
            }
            node = nxt;
        }
        // The last node of the large chain must not point back into the small chain.
        if (largeTail != null) largeTail.next = null;
        if (smallTail == null) return largeHead;
        smallTail.next = largeHead;
        return smallHead;
    }
}
