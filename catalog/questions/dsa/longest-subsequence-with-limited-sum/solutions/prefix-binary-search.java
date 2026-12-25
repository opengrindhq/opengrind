class Solution {
    public int[] answerQueries(int[] nums, int[] queries) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int[] totals = new int[ordered.length]; // totals[i] adds up the i + 1 smallest numbers
        int total = 0; // at most 1000 numbers of 10^6 each, so 32 bits are enough
        for (int i = 0; i < ordered.length; i++) {
            total += ordered[i];
            totals[i] = total;
        }

        int[] lengths = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int limit = queries[i];
            // lo numbers surely fit, and more than hi surely don't.
            int lo = 0, hi = totals.length;
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int count = mid + 1;
                if (totals[mid] <= limit) lo = count;
                else hi = mid;
            }
            lengths[i] = lo;
        }
        return lengths;
    }
}
