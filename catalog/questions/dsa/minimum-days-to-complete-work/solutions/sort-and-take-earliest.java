class Solution {
    public int minDays(int[] day1, int[] day2) {
        int n = day1.length;
        int[][] works = new int[n][];
        for (int i = 0; i < n; i++) works[i] = new int[]{day1[i], day2[i]};
        Arrays.sort(works, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int prev = 0;
        for (int[] work : works) {
            int d1 = work[0], d2 = work[1];
            prev = d2 >= prev ? d2 : d1;
        }
        return prev;
    }
}
