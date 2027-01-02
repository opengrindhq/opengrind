class Solution {
    public ListNode insertSumEveryK(ListNode head, int k) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        int n = values.size();
        List<Integer> out = new ArrayList<>();
        for (int start = 0; start < n; start += k) {
            int end = Math.min(start + k, n);  // the last group may be shorter
            int total = 0;
            for (int i = start; i < end; i++) {
                total += values.get(i);
                out.add(values.get(i));
            }
            out.add(total);
        }
        ListNode first = null;
        for (int i = out.size() - 1; i >= 0; i--) {
            first = new ListNode(out.get(i), first);
        }
        return first;
    }
}
