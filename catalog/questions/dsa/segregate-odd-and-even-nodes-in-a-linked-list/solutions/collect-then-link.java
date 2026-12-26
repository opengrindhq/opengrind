class Solution {
    public ListNode segregateOddEvenNodes(ListNode head) {
        List<ListNode> oddNodes = new ArrayList<>(), evenNodes = new ArrayList<>();
        ListNode node = head;
        while (node != null) {
            // Not "== 1": a negative odd value has a remainder of -1 here.
            if (node.val % 2 != 0) {
                oddNodes.add(node);
            } else {
                evenNodes.add(node);
            }
            node = node.next;
        }

        List<ListNode> nodes = new ArrayList<>(oddNodes);
        nodes.addAll(evenNodes);
        if (nodes.isEmpty()) {
            return null;
        }
        for (int i = 0; i + 1 < nodes.size(); i++) {
            nodes.get(i).next = nodes.get(i + 1);
        }
        nodes.get(nodes.size() - 1).next = null;
        return nodes.get(0);
    }
}
