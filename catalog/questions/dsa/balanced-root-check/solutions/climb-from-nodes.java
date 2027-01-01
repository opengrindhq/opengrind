class Solution {
    public boolean equalSideHeights(int[] values) {
        if (values[0] == -1) return true;
        int[] parent = new int[values.length];
        Arrays.fill(parent, -1);
        int[] order = new int[values.length];
        int head = 0, tail = 0;
        order[tail++] = 0;
        int nxt = 1;
        while (head < tail) {
            int node = order[head++];
            for (int entry = nxt; entry <= nxt + 1; entry++) {
                if (values[entry] != -1) {
                    parent[entry] = node;
                    order[tail++] = entry;
                }
            }
            nxt += 2;
        }

        int leftHeight = 0, rightHeight = 0;
        for (int k = 1; k < tail; k++) {
            int bottom = order[k];
            int top = bottom;
            int depth = 1;
            while (parent[top] != 0) {
                top = parent[top];
                depth++;
            }
            if (top == 1) leftHeight = Math.max(leftHeight, depth);
            else rightHeight = Math.max(rightHeight, depth);
        }
        return leftHeight == rightHeight;
    }
}
