class Solution {
    public int[][] substringXorQueries(String s, int[][] queries) {
        final int longest = 30;  // a value below 2^30 needs at most 30 binary digits
        Map<Integer, int[]> found = new HashMap<>();  // value -> {start, end} of its shortest substring, the earliest one when lengths tie
        int n = s.length();
        for (int start = 0; start < n; start++) {
            int value = 0;
            for (int end = start; end < Math.min(n, start + longest); end++) {
                int digit = s.charAt(end) - '0';
                int doubled = value * 2;
                value = doubled + digit;
                int length = end - start + 1;
                int[] kept = found.get(value);
                int keptLength = kept == null ? longest + 1 : kept[1] - kept[0] + 1;  // none yet: longer than any
                if (length < keptLength) found.put(value, new int[] {start, end});
            }
        }
        int[][] answers = new int[queries.length][];
        for (int i = 0; i < queries.length; i++) {
            int first = queries[i][0], second = queries[i][1];
            int target = first ^ second;
            int[] span = found.get(target);
            int left = span == null ? -1 : span[0];
            int right = span == null ? -1 : span[1];
            answers[i] = new int[] {left, right};
        }
        return answers;
    }
}
