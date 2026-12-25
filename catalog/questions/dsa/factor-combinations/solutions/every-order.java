class Solution {
    public List<List<Integer>> getFactors(int n) {
        Set<List<Integer>> found = new HashSet<>();
        walk(n, new ArrayList<>(), found);
        return new ArrayList<>(found);
    }

    private void walk(int left, List<Integer> path, Set<List<Integer>> found) {
        for (int f = 2; f < left; f++) {
            if (left % f != 0) continue;
            int rest = left / f;
            // Every order of one combination sorts the same way, so the set keeps it once.
            List<Integer> combo = new ArrayList<>(path);
            combo.add(f);
            combo.add(rest);
            Collections.sort(combo);
            found.add(combo);
            path.add(f);
            walk(rest, path, found);
            path.remove(path.size() - 1);
        }
    }
}
