import java.util.ArrayList;
import java.util.List;

class Solution {
    public ListNode deleteDuplicates(ListNode head) {
        List<Integer> values = new ArrayList<>();
        ListNode node = head;
        while (node != null) {
            values.add(node.val);
            node = node.next;
        }

        ListNode dummy = new ListNode(0, head);
        ListNode prev = dummy;
        node = head;
        while (node != null) {
            int count = 0; // reads the whole list again
            for (int value : values) {
                if (value == node.val) count++;
            }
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
