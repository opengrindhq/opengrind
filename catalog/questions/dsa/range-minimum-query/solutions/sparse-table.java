class Solution {
    public int[] rangeMin(int[] finish_times, int[][] queries) {
        int n = finish_times.length;
        List<int[]> table = new ArrayList<>();
        table.add(finish_times.clone());
        for (int size = 1; 2 * size <= n; size *= 2) {
            int[] prev = table.get(table.size() - 1);
            int[] cur = new int[n - 2 * size + 1];
            for (int i = 0; i < cur.length; i++) cur[i] = Math.min(prev[i], prev[i + size]);
            table.add(cur);
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int left = queries[q][0], right = queries[q][1];
            int k = 31 - Integer.numberOfLeadingZeros(right - left + 1);
            int[] block = table.get(k);
            answers[q] = Math.min(block[left], block[right - (1 << k) + 1]);
        }
        return answers;
    }
}
