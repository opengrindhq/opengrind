class Solution {
    public int[] nodesBetweenCriticalPoints(ListNode head) {
        int first = -1;
        int last = -1;
        int minGap = Integer.MAX_VALUE;
        ListNode prev = head;
        ListNode cur = head.next;
        int index = 1;
        while (cur.next != null) {
            ListNode nxt = cur.next;
            if ((cur.val > prev.val && cur.val > nxt.val) || (cur.val < prev.val && cur.val < nxt.val)) {
                if (first == -1) {
                    first = index;
                } else {
                    minGap = Math.min(minGap, index - last);
                }
                last = index;
            }
            prev = cur;
            cur = nxt;
            index++;
        }
        if (first == -1 || first == last) {
            return new int[]{-1, -1};
        }
        return new int[]{minGap, last - first};
    }
}
