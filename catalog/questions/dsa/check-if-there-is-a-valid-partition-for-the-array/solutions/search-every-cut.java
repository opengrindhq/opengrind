import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public boolean validPartition(int[] nums) {
        int n = nums.length;
        // Start positions still to try. Every choice is explored; nothing is remembered.
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(0);
        while (!todo.isEmpty()) {
            int start = todo.pop();
            if (start == n) return true;
            if (start + 2 <= n && nums[start] == nums[start + 1]) todo.push(start + 2);
            if (start + 3 <= n) {
                int a = nums[start], b = nums[start + 1], c = nums[start + 2];
                if ((a == b && b == c) || (b == a + 1 && c == b + 1)) todo.push(start + 3);
            }
        }
        return false;
    }
}
