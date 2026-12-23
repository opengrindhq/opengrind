class Solution {
    public List<List<Integer>> subsetsWithDup(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        List<List<Integer>> out = new ArrayList<>();
        build(ordered, 0, new ArrayList<>(), out);
        return out;
    }

    private void build(int[] ordered, int start, List<Integer> path, List<List<Integer>> out) {
        out.add(new ArrayList<>(path));
        for (int i = start; i < ordered.length; i++) {
            // Equal values are next to each other. A repeat that is not the first choice here would start the same subset again.
            if (i > start && ordered[i] == ordered[i - 1]) continue;
            path.add(ordered[i]);
            build(ordered, i + 1, path, out);
            path.remove(path.size() - 1);
        }
    }
}
