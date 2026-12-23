import java.util.*;

class Solution {
    public ListNode getIntersectionNode(ListNode headA, ListNode headB) {
        Set<ListNode> seen = new HashSet<>();
        ListNode node = headA;
        while (node != null) {
            seen.add(node);
            node = node.next;
        }
        node = headB;
        while (node != null) {
            if (seen.contains(node)) return node;
            node = node.next;
        }
        return null;
    }
}
