import java.util.ArrayList;
import java.util.List;

class Solution {
    public ListNode removeNthFromEnd(ListNode head, int n) {
        ListNode dummy = new ListNode(0, head); // stands in front, so the first node has a node before it too
        List<ListNode> nodes = new ArrayList<>();
        ListNode cur = dummy;
        while (cur != null) {
            nodes.add(cur);
            cur = cur.next;
        }
        int back = n + 1; // the node before the target is one place further back than the target
        ListNode before = nodes.get(nodes.size() - back);
        before.next = before.next.next;
        return dummy.next;
    }
}
