class Solution {
    public int[] distinctSums(int a, int b, int k) {
        TreeSet<Integer> sums = new TreeSet<>();
        for (int countA = 0; countA <= k; countA++) {
            int countB = k - countA;
            int total = countA * a + countB * b;
            sums.add(total);
        }
        return sums.stream().mapToInt(Integer::intValue).toArray();
    }
}
