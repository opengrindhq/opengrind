class Solution {
    public int[] distinctSums(int a, int b, int k) {
        TreeSet<Integer> sums = new TreeSet<>();
        for (int i = 0; i <= k; i++) {
            sums.add(i * a + (k - i) * b);
        }
        return sums.stream().mapToInt(Integer::intValue).toArray();
    }
}
