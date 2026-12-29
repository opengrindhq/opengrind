import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countNodes(ListNode head) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        return values.size();
    }
}
