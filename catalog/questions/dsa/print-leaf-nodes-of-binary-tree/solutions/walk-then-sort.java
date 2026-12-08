class Solution {
    public int[] printLeafNodes(int[] tree) {
        int n = tree.length;
        // Each queued entry is {column, depth, value}. Parents take the next two entries as children.
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{0, 0, tree[0]});
        List<int[]> leaves = new ArrayList<>();
        int pos = 1;
        while (!queue.isEmpty()) {
            int[] node = queue.poll();
            int col = node[0], depth = node[1], value = node[2];
            int left = pos < n ? tree[pos] : -1;
            int right = pos + 1 < n ? tree[pos + 1] : -1;
            pos += 2;
            if (left == -1 && right == -1) {
                leaves.add(new int[]{col, depth, value});
            }
            if (left != -1) {
                queue.add(new int[]{col - 1, depth + 1, left});
            }
            if (right != -1) {
                queue.add(new int[]{col + 1, depth + 1, right});
            }
        }
        leaves.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0])
                : a[1] != b[1] ? Integer.compare(a[1], b[1])
                : Integer.compare(a[2], b[2]));
        int[] result = new int[leaves.size()];
        for (int i = 0; i < leaves.size(); i++) {
            result[i] = leaves.get(i)[2];
        }
        return result;
    }
}
