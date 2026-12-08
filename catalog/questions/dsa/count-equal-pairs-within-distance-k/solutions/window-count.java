class Solution {
    public long countEqualPairs(int[] code, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        for (int j = 0; j < code.length; j++) {
            if (j - k - 1 >= 0) {
                counts.merge(code[j - k - 1], -1, Integer::sum);
            }
            total += counts.getOrDefault(code[j], 0);
            counts.merge(code[j], 1, Integer::sum);
        }
        return total;
    }
}
