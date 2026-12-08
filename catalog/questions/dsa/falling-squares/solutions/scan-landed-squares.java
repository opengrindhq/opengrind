class Solution {
    public int[] fallingSquares(int[][] positions) {
        int n = positions.length;
        long[] lefts = new long[n];
        long[] sides = new long[n];
        long[] tops = new long[n];
        int[] answer = new int[n];
        long best = 0;
        for (int i = 0; i < n; i++) {
            long left = positions[i][0];
            long side = positions[i][1];
            long right = left + side;
            long base = 0;
            for (int j = 0; j < i; j++) {
                if (lefts[j] < right && left < lefts[j] + sides[j]) base = Math.max(base, tops[j]);
            }
            lefts[i] = left;
            sides[i] = side;
            tops[i] = base + side;
            best = Math.max(best, tops[i]);
            answer[i] = (int) best;
        }
        return answer;
    }
}
