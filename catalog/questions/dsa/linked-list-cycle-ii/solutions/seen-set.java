import java.util.*;

class Solution {
    public ListNode detectCycle(ListNode head) {
        Set<ListNode> seen = new HashSet<>();
        ListNode node = head;
        while (node != null) {
            if (seen.contains(node)) return node;
            seen.add(node);
            node = node.next;
        }
        return null;
    }
}
