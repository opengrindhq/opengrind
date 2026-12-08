class Solution {
    public ListNode segregateOddEvenNodes(ListNode head) {
        ListNode oddHead = null, oddTail = null;
        ListNode evenHead = null, evenTail = null;
        ListNode node = head;
        while (node != null) {
            ListNode following = node.next;
            // Not "== 1": a negative odd value has a remainder of -1 here.
            if (node.val % 2 != 0) {
                if (oddTail == null) {
                    oddHead = node;
                } else {
                    oddTail.next = node;
                }
                oddTail = node;
            } else {
                if (evenTail == null) {
                    evenHead = node;
                } else {
                    evenTail.next = node;
                }
                evenTail = node;
            }
            node = following;
        }

        if (evenTail != null) {
            evenTail.next = null;
        }
        if (oddTail == null) {
            return evenHead;
        }
        oddTail.next = evenHead;
        return oddHead;
    }
}
