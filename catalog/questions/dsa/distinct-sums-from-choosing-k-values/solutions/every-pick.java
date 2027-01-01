class Solution {
    public int[] distinctSums(int a, int b, int k) {
        TreeSet<Integer> sums = new TreeSet<>();
        pick(k, 0, a, b, sums);
        return sums.stream().mapToInt(Integer::intValue).toArray();
    }

    private void pick(int left, int soFar, int a, int b, TreeSet<Integer> sums) {
        if (left == 0) {
            int total = soFar;
            sums.add(total);
            return;
        }
        for (int worth : new int[]{a, b}) {
            pick(left - 1, soFar + worth, a, b, sums);
        }
    }
}
