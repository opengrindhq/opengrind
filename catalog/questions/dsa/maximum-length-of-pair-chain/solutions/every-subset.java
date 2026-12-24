class Solution {
    public int findLongestChain(int[][] pairs) {
        int[][] ordered = pairs.clone();
        Arrays.sort(ordered, (x, y) -> Integer.compare(x[1], y[1]));
        int n = ordered.length;
        int best = 0;
        // Each mask from 1 to 2^n - 1 names one set: bit i says whether ordered[i] is in it.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<int[]> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) picked.add(ordered[i]);
            }
            int size = picked.size();
            boolean isChain = true;
            for (int k = 0; k + 1 < size; k++) {
                if (picked.get(k)[1] >= picked.get(k + 1)[0]) isChain = false;
            }
            if (isChain) best = Math.max(best, size);
        }
        return best;
    }
}
