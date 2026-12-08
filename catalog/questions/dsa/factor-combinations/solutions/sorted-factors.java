class Solution {
    public List<List<Integer>> getFactors(int n) {
        List<List<Integer>> result = new ArrayList<>();
        walk(n, 2, new ArrayList<>(), result);
        return result;
    }

    private void walk(int left, int smallest, List<Integer> path, List<List<Integer>> result) {
        for (int f = smallest; f * f <= left; f++) {
            if (left % f != 0) continue;
            List<Integer> combo = new ArrayList<>(path);
            combo.add(f);
            combo.add(left / f);
            result.add(combo);
            path.add(f);
            walk(left / f, f, path, result);
            path.remove(path.size() - 1);
        }
    }
}
