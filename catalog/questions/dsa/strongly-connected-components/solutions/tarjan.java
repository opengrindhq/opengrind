import java.util.*;

class Solution {
    private List<List<Integer>> adj;
    private int[] index, low, stack;
    private boolean[] onStack;
    private int top, timer, count;

    public int countStrongComponents(int n, int[][] edges) {
        adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) adj.get(e[0]).add(e[1]);
        index = new int[n];
        low = new int[n];
        Arrays.fill(index, -1);
        onStack = new boolean[n];
        stack = new int[n];
        top = 0;
        timer = 0;
        count = 0;
        for (int v = 0; v < n; v++) {
            if (index[v] == -1) visit(v);
        }
        return count;
    }

    private void visit(int v) {
        index[v] = low[v] = timer++;
        stack[top++] = v;
        onStack[v] = true;
        for (int to : adj.get(v)) {
            if (index[to] == -1) {
                visit(to);
                low[v] = Math.min(low[v], low[to]);
            } else if (onStack[to]) {
                low[v] = Math.min(low[v], index[to]);
            }
        }
        if (low[v] == index[v]) {
            count++;
            int w;
            do {
                w = stack[--top];
                onStack[w] = false;
            } while (w != v);
        }
    }
}
