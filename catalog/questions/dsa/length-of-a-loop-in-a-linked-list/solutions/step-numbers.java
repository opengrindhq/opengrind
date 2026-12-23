class Solution {
    public int loopLength(ListNode head) {
        Map<ListNode, Integer> firstStep = new HashMap<>();
        ListNode node = head;
        int step = 0;
        while (node != null) {
            if (firstStep.containsKey(node)) {
                int first = firstStep.get(node);
                int length = step - first;
                return length;
            }
            firstStep.put(node, step);
            node = node.next;
            step++;
        }
        return 0;
    }
}
