import java.util.*;

class Solution {
    public boolean isKBalanced(ListNode head, int k) {
        List<Integer> values = new ArrayList<>();
        for (ListNode node = head; node != null; node = node.next) values.add(node.val);
        int n = values.size();
        for (int i = 0; i < n; i++) {
            // values[i] itself is in neither sum.
            long before = 0;
            for (int j = 0; j < i; j++) before += values.get(j);
            long after = 0;
            for (int j = i + 1; j < n; j++) after += values.get(j);
            long gap = Math.abs(before - after);
            if (gap > k) return false;
        }
        return true;
    }
}
