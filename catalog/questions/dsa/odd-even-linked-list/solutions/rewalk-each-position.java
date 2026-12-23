class Solution {
    public ListNode oddEvenList(ListNode head) {
        int count = 0;
        for (ListNode node = head; node != null; node = node.next) count++;
        List<Integer> order = new ArrayList<>();
        for (int index = 0; index < count; index += 2) order.add(index);
        for (int index = 1; index < count; index += 2) order.add(index);
        List<ListNode> nodes = new ArrayList<>();
        for (int index : order) {
            ListNode node = head;
            for (int step = 0; step < index; step++) node = node.next;
            nodes.add(node);
        }
        for (int i = 0; i + 1 < nodes.size(); i++) nodes.get(i).next = nodes.get(i + 1);
        if (nodes.isEmpty()) return null;
        nodes.get(nodes.size() - 1).next = null;
        return nodes.get(0);
    }
}
