class Solution {
    public ListNode mergeTwoLists(ListNode list1, ListNode list2) {
        List<Integer> values = new ArrayList<>();
        ListNode node = list1;
        while (node != null) {
            values.add(node.val);
            node = node.next;
        }
        node = list2;
        while (node != null) {
            values.add(node.val);
            node = node.next;
        }
        Collections.sort(values);
        ListNode head = null;
        for (int i = values.size() - 1; i >= 0; i--) {
            int v = values.get(i);
            head = new ListNode(v, head);
        }
        return head;
    }
}
