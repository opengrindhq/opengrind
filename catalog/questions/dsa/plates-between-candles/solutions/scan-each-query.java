class Solution {
    public int[] platesBetweenCandles(String s, int[][] queries) {
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            boolean seenCandle = false;
            int pending = 0;
            int total = 0;
            // Walk the part of the row, collecting plates after the first candle; a candle closes them.
            for (int i = l; i <= r; i++) {
                if (s.charAt(i) == '|') {
                    total += pending;
                    pending = 0;
                    seenCandle = true;
                } else if (seenCandle) {
                    pending++;
                }
            }
            answers[q] = total;
        }
        return answers;
    }
}
