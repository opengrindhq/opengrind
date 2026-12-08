class Solution {
    public int[][] substringXorQueries(String s, int[][] queries) {
        // A value below 2^30 needs at most 30 binary digits, so only substrings up to 30 characters matter.
        Map<Long, int[]> found = new HashMap<>();  // value -> {start, end} of the shortest substring, earliest start first
        int n = s.length();
        for (int start = 0; start < n; start++) {
            long value = 0;
            for (int end = start; end < n && end < start + 30; end++) {
                value = value * 2 + (s.charAt(end) == '1' ? 1 : 0);
                int[] span = found.get(value);
                if (span == null || end - start < span[1] - span[0]) {
                    found.put(value, new int[] {start, end});
                }
            }
        }
        int[][] answers = new int[queries.length][];
        for (int i = 0; i < queries.length; i++) {
            int[] span = found.get((long) queries[i][0] ^ queries[i][1]);
            answers[i] = span == null ? new int[] {-1, -1} : new int[] {span[0], span[1]};
        }
        return answers;
    }
}
