class Solution {
    public void reorderList(ListNode head) {
        List<ListNode> nodes = new ArrayList<>();
        ListNode node = head;
        while (node != null) {
            nodes.add(node);
            node = node.next;
        }
        int i = 0, j = nodes.size() - 1;
        while (i < j) {
            nodes.get(i).next = nodes.get(j);
            i += 1;
            if (i == j) {
                break;
            }
            nodes.get(j).next = nodes.get(i);
            j -= 1;
        }
        nodes.get(i).next = null;
    }
}
