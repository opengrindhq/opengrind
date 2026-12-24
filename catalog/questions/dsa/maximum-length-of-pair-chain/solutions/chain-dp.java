class Solution {
    public int findLongestChain(int[][] pairs) {
        int[][] ordered = pairs.clone();
        Arrays.sort(ordered, (x, y) -> Integer.compare(x[1], y[1]));
        int n = ordered.length;
        // best[i]: the most pairs in a chain whose last pair is ordered[i].
        int[] best = new int[n];
        int longest = 0;
        for (int i = 0; i < n; i++) {
            int left = ordered[i][0];
            int before = 0;  // the longest chain that ends before this pair starts
            for (int j = 0; j < i; j++) {
                if (ordered[j][1] < left) before = Math.max(before, best[j]);
            }
            best[i] = before + 1;
            longest = Math.max(longest, best[i]);
        }
        return longest;
    }
}
