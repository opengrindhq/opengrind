class Solution {
    public List<List<Integer>> partitionIntoParts(int n, int m) {
        List<List<Integer>> result = new ArrayList<>();
        build(n, m, 1, new ArrayList<>(), result);
        return result;
    }

    private void build(int remaining, int partsLeft, int smallest, List<Integer> current, List<List<Integer>> result) {
        if (partsLeft == 0) {
            if (remaining == 0) {
                List<Integer> way = new ArrayList<>(current);
                result.add(way);
            }
            return;
        }
        // The next part is the smallest of the parts left, so it is at most an even share of what remains.
        int share = remaining / partsLeft;
        for (int p = smallest; p <= share; p++) {
            current.add(p);
            build(remaining - p, partsLeft - 1, p, current, result);
            current.remove(current.size() - 1);
        }
    }
}
