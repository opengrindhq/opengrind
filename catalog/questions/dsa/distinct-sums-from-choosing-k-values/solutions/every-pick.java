class Solution {
    public int[] distinctSums(int a, int b, int k) {
        List<Integer> totals = new ArrayList<>();
        pick(k, 0, a, b, totals);
        TreeSet<Integer> distinct = new TreeSet<>(totals);
        return distinct.stream().mapToInt(Integer::intValue).toArray();
    }

    private void pick(int left, int soFar, int a, int b, List<Integer> totals) {
        if (left == 0) {
            int total = soFar;
            totals.add(total);
            return;
        }
        for (int worth : new int[]{a, b}) {
            pick(left - 1, soFar + worth, a, b, totals);
        }
    }
}
