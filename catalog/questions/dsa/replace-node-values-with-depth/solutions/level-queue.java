class Solution {
    public int[] replaceWithDepth(int[] nodes) {
        int[] out = nodes.clone();
        // Queue items are {slot of a real node, its depth}. Real nodes are queued in list order.
        ArrayDeque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[]{0, 0});
        int nextSlot = 1;
        while (!queue.isEmpty()) {
            int[] front = queue.poll();
            int pos = front[0], depth = front[1];
            out[pos] = depth;
            // The next two unused slots belong to this node.
            int left = nextSlot, right = nextSlot + 1;
            nextSlot += 2;
            int childDepth = depth + 1;
            for (int slot : new int[]{left, right}) {
                if (slot < nodes.length && nodes[slot] != -1) {
                    queue.add(new int[]{slot, childDepth});
                }
            }
        }
        return out;
    }
}
