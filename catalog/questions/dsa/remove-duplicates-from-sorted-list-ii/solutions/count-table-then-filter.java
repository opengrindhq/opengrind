import java.util.HashMap;
import java.util.Map;

class Solution {
    public ListNode deleteDuplicates(ListNode head) {
        Map<Integer, Integer> counts = new HashMap<>();
        ListNode node = head;
        while (node != null) {
            counts.merge(node.val, 1, Integer::sum);
            node = node.next;
        }

        ListNode dummy = new ListNode(0, head);
        ListNode prev = dummy;
        node = head;
        while (node != null) {
            int count = counts.get(node.val);
            if (count > 1) {
                prev.next = node.next;
            } else {
                prev = node;
            }
            node = node.next;
        }
        return dummy.next;
    }
}
