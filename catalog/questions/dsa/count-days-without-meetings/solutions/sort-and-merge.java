class Solution {
    public int countDays(int days, int[][] meetings) {
        int[][] ordered = meetings.clone();
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[0], b[0]));
        long covered = 0;
        int blockStart = ordered[0][0], blockEnd = ordered[0][1];
        for (int i = 1; i < ordered.length; i++) {
            int start = ordered[i][0], end = ordered[i][1];
            if (start > blockEnd) {
                covered += blockEnd - blockStart + 1;
                blockStart = start;
                blockEnd = end;
            } else {
                blockEnd = Math.max(blockEnd, end);
            }
        }
        covered += blockEnd - blockStart + 1;
        return days - (int) covered;
    }
}
