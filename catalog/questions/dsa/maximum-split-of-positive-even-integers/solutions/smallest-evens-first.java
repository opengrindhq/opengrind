class Solution {
    public long[] maximumEvenSplit(long finalSum) {
        if (finalSum % 2 != 0) return new long[0];
        List<Long> parts = new ArrayList<>();
        long even = 2, remaining = finalSum;
        // Take the next even number while the rest stays bigger than it; the last part takes whatever is left.
        while (remaining > 2 * even) {
            parts.add(even);
            remaining -= even;
            even += 2;
        }
        parts.add(remaining);
        long[] out = new long[parts.size()];
        for (int i = 0; i < out.length; i++) out[i] = parts.get(i);
        return out;
    }
}
