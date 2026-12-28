class Solution {
    public int[] processQueries(int[] queries, int m) {
        int q = queries.length;
        int size = m + q;
        int[] tree = new int[size + 1];
        int[] slot = new int[m + 1];
        for (int v = 1; v <= m; v++) {
            slot[v] = q + v - 1;
            add(tree, size, slot[v], 1);
        }
        int front = q - 1;
        int[] answers = new int[q];
        for (int i = 0; i < q; i++) {
            int v = queries[i];
            int s = slot[v];
            int position = countBefore(tree, s);
            answers[i] = position;
            add(tree, size, s, -1);
            add(tree, size, front, 1);
            slot[v] = front;
            front--;
        }
        return answers;
    }

    private static void add(int[] tree, int size, int index, int delta) {
        for (int i = index + 1; i <= size; i += i & -i) tree[i] += delta;
    }

    private static int countBefore(int[] tree, int index) {
        int total = 0;
        for (int i = index; i > 0; i -= i & -i) total += tree[i];
        return total;
    }
}
