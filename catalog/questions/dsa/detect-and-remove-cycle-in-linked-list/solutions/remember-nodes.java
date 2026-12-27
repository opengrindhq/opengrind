import java.util.*;

class Solution {
    public int[] removeCycle(int[] values, int pos) {
        int n = values.length;
        ListNode[] nodes = new ListNode[n];
        for (int i = 0; i < n; i++) nodes[i] = new ListNode(values[i]);
        for (int i = 0; i + 1 < n; i++) nodes[i].next = nodes[i + 1];
        if (pos >= 0) nodes[n - 1].next = nodes[pos];
        ListNode head = nodes[0];
        Set<ListNode> seen = new HashSet<>();
        ListNode tail = null;  // the node passed just before this one
        ListNode node = head;
        while (node != null) {
            if (seen.contains(node)) {
                tail.next = null;  // tail's link led back to a node already passed
                break;
            }
            seen.add(node);
            tail = node;
            node = node.next;
        }
        int[] result = new int[n];
        ListNode read = head;
        for (int i = 0; i < n; i++) {
            result[i] = read.val;
            read = read.next;
        }
        return result;
    }
}
