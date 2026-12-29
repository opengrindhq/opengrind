class Solution {
    public int[] replaceWithDepth(int[] nodes) {
        int[] out = nodes.clone();
        // Slots of the real nodes, in list order. Real node number k owns slots 2k + 1 and 2k + 2.
        List<Integer> real = new ArrayList<>();
        for (int slot = 0; slot < nodes.length; slot++) {
            if (nodes[slot] != -1) real.add(slot);
        }
        for (int pos : real) {
            List<Integer> path = new ArrayList<>();
            path.add(pos);
            while (path.get(path.size() - 1) != 0) {
                path.add(real.get((path.get(path.size() - 1) - 1) / 2));
            }
            int depth = path.size() - 1;
            out[pos] = depth;
        }
        return out;
    }
}
