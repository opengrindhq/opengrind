class Solution {
    public List<List<Integer>> partitionIntoParts(int n, int m) {
        Set<List<Integer>> found = new HashSet<>();
        build(n, m, new ArrayList<>(), found);
        return new ArrayList<>(found);
    }

    private void build(int remaining, int partsLeft, List<Integer> order, Set<List<Integer>> found) {
        if (partsLeft == 1) {
            // The last part takes all that is left. Every order of the same parts sorts the same way.
            List<Integer> combo = new ArrayList<>(order);
            combo.add(remaining);
            Collections.sort(combo);
            found.add(combo);
            return;
        }
        // Leave at least 1 for each later part.
        for (int part = 1; part <= remaining - partsLeft + 1; part++) {
            order.add(part);
            build(remaining - part, partsLeft - 1, order, found);
            order.remove(order.size() - 1);
        }
    }
}
