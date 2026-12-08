class Solution {
    public List<List<Integer>> partitionIntoParts(int n, int m) {
        List<List<Integer>> out = new ArrayList<>();
        build(n, m, 1, new ArrayList<>(), out);
        return out;
    }

    private void build(int remaining, int partsLeft, int smallest, List<Integer> current, List<List<Integer>> out) {
        if (partsLeft == 0) {
            if (remaining == 0) out.add(new ArrayList<>(current));
            return;
        }
        for (int p = smallest; p <= remaining / partsLeft; p++) {
            current.add(p);
            build(remaining - p, partsLeft - 1, p, current, out);
            current.remove(current.size() - 1);
        }
    }
}
