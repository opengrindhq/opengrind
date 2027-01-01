class Solution {
    public long countEqualPairs(int[] code, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        long total = 0;
        for (int j = 0; j < code.length; j++) {
            int value = code[j];
            int gone = j - k - 1;  // the position that has just become too far back
            if (gone >= 0) {
                int old = code[gone];
                counts.put(old, counts.get(old) - 1);
            }
            int partners = counts.getOrDefault(value, 0);
            total += partners;
            counts.put(value, partners + 1);
        }
        return total;
    }
}
