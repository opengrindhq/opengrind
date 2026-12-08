class Solution {
    public int minDays(int[] day1, int[] day2) {
        int n = day1.length;
        int[][] works = new int[n][];
        for (int i = 0; i < n; i++) works[i] = new int[]{day1[i], day2[i]};
        Arrays.sort(works, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int prev = 0;
        for (int[] w : works) prev = w[1] >= prev ? w[1] : w[0];
        return prev;
    }
}
