class Solution {
    public int[] nodesBetweenCriticalPoints(ListNode head) {
        int first = -1;
        int last = -1;
        int minGap = Integer.MAX_VALUE;
        int maxGap = -1;
        ListNode prev = head;
        ListNode cur = head.next;
        int index = 1;
        while (cur.next != null) {
            ListNode nxt = cur.next;
            boolean peak = cur.val > prev.val && cur.val > nxt.val;
            boolean valley = cur.val < prev.val && cur.val < nxt.val;
            if (peak || valley) {
                if (first == -1) {
                    first = index;
                } else {
                    int gap = index - last;
                    minGap = Math.min(minGap, gap);
                    maxGap = index - first;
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
        return new int[]{minGap, maxGap};
    }
}
