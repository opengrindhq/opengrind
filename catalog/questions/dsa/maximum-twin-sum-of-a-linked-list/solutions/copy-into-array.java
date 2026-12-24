import java.util.ArrayList;
import java.util.List;

class Solution {
    public int pairSum(ListNode head) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) {
            values.add(node.val);
        }
        int n = values.size();
        int best = 0;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i; // the twin of index i
            int pair = values.get(i) + values.get(j);
            best = Math.max(best, pair);
        }
        return best;
    }
}
