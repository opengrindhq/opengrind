class Solution {
    public ListNode sortListByValue(ListNode head) {
        ListNode sortedHead = null;
        ListNode node = head;
        while (node != null) {
            ListNode following = node.next;
            if (sortedHead == null || node.val < sortedHead.val) {
                node.next = sortedHead;
                sortedHead = node;
            } else {
                ListNode cur = sortedHead;
                while (cur.next != null && cur.next.val <= node.val) cur = cur.next;
                node.next = cur.next;
                cur.next = node;
            }
            node = following;
        }
        return sortedHead;
    }
}
