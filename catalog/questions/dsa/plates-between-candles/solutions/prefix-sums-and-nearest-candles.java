class Solution {
    public int[] platesBetweenCandles(String s, int[][] queries) {
        int n = s.length();
        // platesBefore[i] counts the plates in s[0..i-1].
        int[] platesBefore = new int[n + 1];
        for (int i = 0; i < n; i++) {
            platesBefore[i + 1] = platesBefore[i] + (s.charAt(i) == '*' ? 1 : 0);
        }
        // nextCandle[i] is the first candle at or after i, or n if there is none.
        int[] nextCandle = new int[n + 1];
        nextCandle[n] = n;
        for (int i = n - 1; i >= 0; i--) {
            nextCandle[i] = (s.charAt(i) == '|') ? i : nextCandle[i + 1];
        }
        // prevCandle[i] is the last candle at or before i, or -1 if there is none.
        int[] prevCandle = new int[n];
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '|') last = i;
            prevCandle[i] = last;
        }
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int a = nextCandle[queries[q][0]];
            int b = prevCandle[queries[q][1]];
            answers[q] = a < b ? platesBefore[b] - platesBefore[a + 1] : 0;
        }
        return answers;
    }
}
