class Solution {
    private int find(Map<Integer, Integer> parent, int x) {
        while (parent.get(x) != x) {
            parent.put(x, parent.get(parent.get(x)));
            x = parent.get(x);
        }
        return x;
    }

    public int[] componentSizeRange(int[][] edges) {
        Map<Integer, Integer> parent = new HashMap<>();
        Map<Integer, Integer> size = new HashMap<>();
        for (int[] edge : edges) {
            int u = edge[0], v = edge[1];
            for (int end : edge) {
                if (!parent.containsKey(end)) {
                    parent.put(end, end);
                    size.put(end, 1);
                }
            }
            int ru = find(parent, u), rv = find(parent, v);
            if (ru != rv) {
                if (size.get(ru) < size.get(rv)) {
                    int swap = ru;
                    ru = rv;
                    rv = swap;
                }
                int kept = size.get(ru), moved = size.get(rv);
                int total = kept + moved;
                parent.put(rv, ru);
                size.put(ru, total);
            }
        }
        int smallest = parent.size(), largest = 0;  // no group is bigger than all the nodes
        for (int node : parent.keySet()) {
            int above = parent.get(node);
            int count = size.get(node);
            if (above == node && count >= 2) {
                smallest = Math.min(smallest, count);
                largest = Math.max(largest, count);
            }
        }
        return new int[]{smallest, largest};
    }
}
