class Solution {
    public List<ListNode> splitAlternating(ListNode head) {
        List<ListNode> first = new ArrayList<>(), second = new ArrayList<>();
        ListNode node = head;
        int place = 1;
        while (node != null) {
            if (place % 2 == 1) first.add(node);
            else second.add(node);
            node = node.next;
            place++;
        }
        for (List<ListNode> row : Arrays.asList(first, second)) {
            for (int i = 0; i + 1 < row.size(); i++) row.get(i).next = row.get(i + 1);
            if (!row.isEmpty()) row.get(row.size() - 1).next = null;
        }
        return new ArrayList<>(Arrays.asList(
            first.isEmpty() ? null : first.get(0),
            second.isEmpty() ? null : second.get(0)));
    }
}
