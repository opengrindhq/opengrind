class Solution {
    public ListNode sortListByValue(ListNode head) {
        ListNode[] heads = new ListNode[3];
        ListNode[] tails = new ListNode[3];
        ListNode node = head;
        while (node != null) {
            ListNode following = node.next;
            node.next = null;
            int v = node.val;
            if (tails[v] == null) heads[v] = node;
            else tails[v].next = node;
            tails[v] = node;
            node = following;
        }
        ListNode outHead = null;
        ListNode outTail = null;
        for (int v = 0; v < 3; v++) {
            if (heads[v] == null) continue;
            if (outTail == null) outHead = heads[v];
            else outTail.next = heads[v];
            outTail = tails[v];
        }
        return outHead;
    }
}
