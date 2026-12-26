class Solution {
    public int[] constructBstInorder(int[] levelOrder) {
        int n = levelOrder.length;
        int[] left = new int[n];
        int[] right = new int[n];
        Arrays.fill(left, -1);
        Arrays.fill(right, -1);
        // A slot is a place where a node may go: {parent, side (0 left, 1 right), low, high}. Its range leaves out both ends.
        ArrayDeque<long[]> slots = new ArrayDeque<>();
        slots.add(new long[]{-1, 0, Long.MIN_VALUE, Long.MAX_VALUE});
        int root = -1;
        for (int i = 0; i < n; i++) {
            long v = levelOrder[i];
            long[] s;
            do {
                s = slots.poll();
            } while (!(s[2] < v && v < s[3]));
            int parent = (int) s[0];
            if (parent == -1) root = i;
            else if (s[1] == 0) left[parent] = i;
            else right[parent] = i;
            slots.add(new long[]{i, 0, s[2], v});
            slots.add(new long[]{i, 1, v, s[3]});
        }
        int[] out = new int[n];
        int k = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        int cur = root;
        while (!stack.isEmpty() || cur != -1) {
            while (cur != -1) {
                stack.push(cur);
                cur = left[cur];
            }
            cur = stack.pop();
            out[k++] = levelOrder[cur];
            cur = right[cur];
        }
        return out;
    }
}
