class Solution {
    public int[] rangeMin(int[] finish_times, int[][] queries) {
        int n = finish_times.length;
        // table.get(k)[i] is the smallest of the 2^k values from index i
        List<int[]> table = new ArrayList<>();
        table.add(finish_times.clone());
        for (int size = 2; size <= n; size *= 2) {
            int half = size / 2;
            int[] prev = table.get(table.size() - 1);
            int[] row = new int[n - size + 1];
            for (int i = 0; i + size <= n; i++) {
                int first = prev[i];          // the block's first half
                int second = prev[i + half];  // its second half
                row[i] = Math.min(first, second);
            }
            table.add(row);
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int length = right - left + 1;
            int k = 31 - Integer.numberOfLeadingZeros(length);
            int size = 1 << k;             // the largest power of two that fits
            int start = right - size + 1;  // the second block ends at right
            int front = table.get(k)[left];
            int back = table.get(k)[start];
            answers[q] = Math.min(front, back);
        }
        return answers;
    }
}
