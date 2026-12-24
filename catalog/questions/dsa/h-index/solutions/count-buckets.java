class Solution {
    public int hIndex(int[] citations) {
        int n = citations.length;
        int[] buckets = new int[n + 1];
        for (int c : citations) {
            int bucket = Math.min(c, n); // h never goes above n, so a larger count can share the top bucket
            buckets[bucket]++;
        }
        int reached = 0; // papers with at least h citations
        for (int h = n; h >= 0; h--) {
            reached += buckets[h];
            if (reached >= h) return h;
        }
        return 0;
    }
}
