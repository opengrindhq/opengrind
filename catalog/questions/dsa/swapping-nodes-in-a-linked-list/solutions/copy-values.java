import java.util.ArrayList;
import java.util.List;

class Solution {
    public ListNode swapNodes(ListNode head, int k) {
        ListNode node = head;
        List<Integer> values = new ArrayList<>();
        while (node != null) {
            values.add(node.val);
            node = node.next;
        }
        int front = k - 1;
        int back = values.size() - k;
        int tmp = values.get(front);
        values.set(front, values.get(back));
        values.set(back, tmp);
        node = head;
        for (int value : values) {
            node.val = value;
            node = node.next;
        }
        return head;
    }
}
