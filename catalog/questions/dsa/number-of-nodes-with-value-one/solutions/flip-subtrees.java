import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int countOnes(int n, int[] queries) {
        int[] value = new int[n + 1];
        for (int q : queries) {
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(q);
            while (!stack.isEmpty()) {
                int v = stack.pop();
                value[v] ^= 1;
                for (int c = 2 * v; c <= 2 * v + 1; c++) {
                    if (c <= n) stack.push(c);
                }
            }
        }
        int total = 0;
        for (int x : value) total += x;
        return total;
    }
}
