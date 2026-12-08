class Solution {
    public int[][] sortDates(int[][] dates) {
        Arrays.sort(dates, (a, b) -> {
            if (a[2] != b[2]) return Integer.compare(a[2], b[2]);
            if (a[1] != b[1]) return Integer.compare(a[1], b[1]);
            return Integer.compare(a[0], b[0]);
        });
        return dates;
    }
}
