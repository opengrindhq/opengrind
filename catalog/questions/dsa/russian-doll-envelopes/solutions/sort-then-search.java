class Solution {
    public int maxEnvelopes(int[][] envelopes) {
        // Equal widths go tallest first, so an envelope can never follow one of its own width in a rising run.
        int[][] ordered = envelopes.clone();
        Arrays.sort(ordered, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(b[1], a[1]));
        // tails[k] is the smallest outermost height of any nest of k + 1 envelopes so far.
        int[] tails = new int[ordered.length];
        int size = 0; // how many of tails are in use
        for (int[] envelope : ordered) {
            int h = envelope[1];
            // Binary search for the first height kept that is not smaller than h.
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] < h) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            tails[lo] = h;
            if (lo == size) size++;
        }
        return size;
    }
}
