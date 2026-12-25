class Solution {
    public List<List<Integer>> getFactors(int n) {
        List<List<Integer>> result = new ArrayList<>();
        walk(n, 2, new ArrayList<>(), result);
        return result;
    }

    private void walk(int left, int smallest, List<Integer> path, List<List<Integer>> result) {
        // A factor past the square root would leave a partner smaller than itself: out of order.
        int last = (int) Math.sqrt(left);
        for (int f = smallest; f <= last; f++) {
            if (left % f != 0) continue;
            int rest = left / f;
            List<Integer> combo = new ArrayList<>(path);
            combo.add(f);
            combo.add(rest);
            result.add(combo);
            path.add(f);
            // Pass f, not f + 1: the same factor may be used again, but never a smaller one.
            walk(rest, f, path, result);
            path.remove(path.size() - 1);
        }
    }
}
