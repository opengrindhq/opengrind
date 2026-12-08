class Solution {
    public List<List<Integer>> partitions(int n) {
        List<List<Integer>> result = new ArrayList<>();
        build(n, 1, new ArrayList<>(), result);
        return result;
    }

    private void build(int remaining, int smallest, List<Integer> current, List<List<Integer>> result) {
        if (remaining == 0) {
            result.add(new ArrayList<>(current));
            return;
        }
        for (int part = smallest; part <= remaining; part++) {
            current.add(part);
            build(remaining - part, part, current, result);
            current.remove(current.size() - 1);
        }
    }
}
