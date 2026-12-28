class Solution {
    public List<List<Integer>> partitions(int n) {
        Set<List<Integer>> found = new HashSet<>();
        walk(n, new ArrayList<>(), found);
        return new ArrayList<>(found);
    }

    private void walk(int remaining, List<Integer> order, Set<List<Integer>> found) {
        if (remaining == 0) {
            // Every order of the same parts sorts the same way, so the set keeps it once.
            List<Integer> combo = new ArrayList<>(order);
            Collections.sort(combo);
            found.add(combo);
            return;
        }
        for (int part = 1; part <= remaining; part++) {
            order.add(part);
            walk(remaining - part, order, found);
            order.remove(order.size() - 1);
        }
    }
}
