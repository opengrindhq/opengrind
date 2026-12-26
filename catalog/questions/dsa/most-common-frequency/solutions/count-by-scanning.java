class Solution {
    public int mostCommonFrequency(int[] nums) {
        Set<Integer> values = new HashSet<>();
        for (int x : nums) values.add(x);
        List<Integer> freqs = new ArrayList<>();
        // Scan the whole list once for each distinct value.
        for (int v : values) {
            int f = 0;
            for (int x : nums) {
                if (x == v) f++;
            }
            freqs.add(f);
        }
        int bestF = 0, bestCount = 0;
        // A TreeSet keeps its items sorted, so the smallest count comes first.
        for (int f : new TreeSet<>(freqs)) {
            int c = Collections.frequency(freqs, f);
            if (c > bestCount) {
                bestF = f;
                bestCount = c;
            }
        }
        return bestF;
    }
}
