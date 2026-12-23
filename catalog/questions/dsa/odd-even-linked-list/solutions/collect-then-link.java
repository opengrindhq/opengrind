class Solution {
    public ListNode oddEvenList(ListNode head) {
        List<ListNode> nodes = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) nodes.add(node);
        List<ListNode> order = new ArrayList<>();
        for (int i = 0; i < nodes.size(); i += 2) order.add(nodes.get(i));
        for (int i = 1; i < nodes.size(); i += 2) order.add(nodes.get(i));
        for (int i = 0; i + 1 < order.size(); i++) {
            ListNode a = order.get(i), b = order.get(i + 1);
            a.next = b;
        }
        if (order.isEmpty()) return null;
        order.get(order.size() - 1).next = null;
        return order.get(0);
    }
}
