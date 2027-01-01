class Solution {
    public long countPatternMatches(long low, long high) {
        long total = 0;
        for (long x = low; x <= high; x++) {
            String text = Long.toBinaryString(x);
            if (text.contains("101")) total++;
        }
        return total;
    }
}
