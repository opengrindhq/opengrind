import java.util.*;

class Solution {
    public int inorderSuccessor(int[] val, int[] left, int[] right, int[] parent, int node) {
        int root = node;
        while (parent[root] != -1) root = parent[root];
        Deque<Integer> stack = new ArrayDeque<>();
        int cur = root;
        boolean seen = false;
        while (!stack.isEmpty() || cur != -1) {
            // Go as far left as possible, keeping the nodes passed on the way for later.
            while (cur != -1) {
                stack.push(cur);
                cur = left[cur];
            }
            int visited = stack.pop();
            if (seen) return visited; // the first node visited after the given one
            seen = visited == node;
            cur = right[visited];
        }
        return -1;
    }
}
