class Solution {
    public int[] pathInZigZagTree(int label) {
        ArrayList<Integer> path = new ArrayList<>();
        int node = label;
        path.add(node);
        while (node > 1) {
            int row = 32 - Integer.numberOfLeadingZeros(node);
            // Position of the node as if its row ran left to right.
            int normal = row % 2 == 1 ? node : (3 << (row - 1)) - 1 - node;
            int parent = normal / 2;
            // The parent's row may run right to left, so turn its position back into a label.
            if ((row - 1) % 2 == 0) parent = (3 << (row - 2)) - 1 - parent;
            node = parent;
            path.add(node);
        }
        int[] result = new int[path.size()];
        for (int i = 0; i < result.length; i++) result[i] = path.get(path.size() - 1 - i);
        return result;
    }
}
