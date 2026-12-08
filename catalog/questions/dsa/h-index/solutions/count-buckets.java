class Solution {
    public int hIndex(int[] citations) {
        int n = citations.length;
        int[] buckets = new int[n + 1];
        for (int c : citations) buckets[Math.min(c, n)]++;
        int reached = 0;
        for (int h = n; h >= 0; h--) {
            reached += buckets[h];
            if (reached >= h) return h;
        }
        return 0;
    }
}
