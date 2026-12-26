import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public boolean canTraverseAllPairs(int[] nums) {
        int n = nums.length;
        boolean[] reached = new boolean[n];
        reached[0] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int i = stack.pop();
            for (int j = 0; j < n; j++) {
                if (!reached[j]) {
                    int shared = gcd(nums[i], nums[j]);
                    if (shared > 1) {
                        reached[j] = true;
                        stack.push(j);
                    }
                }
            }
        }
        for (boolean r : reached) {
            if (!r) return false;
        }
        return true;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }
}
