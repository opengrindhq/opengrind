class Solution {
    public int countDays(int days, int[][] meetings) {
        Arrays.sort(meetings, (a, b) -> Integer.compare(a[0], b[0]));
        long covered = 0;
        int blockStart = meetings[0][0], blockEnd = meetings[0][1];
        for (int i = 1; i < meetings.length; i++) {
            if (meetings[i][0] > blockEnd) {
                covered += blockEnd - blockStart + 1;
                blockStart = meetings[i][0];
                blockEnd = meetings[i][1];
            } else {
                blockEnd = Math.max(blockEnd, meetings[i][1]);
            }
        }
        covered += blockEnd - blockStart + 1;
        return days - (int) covered;
    }
}
