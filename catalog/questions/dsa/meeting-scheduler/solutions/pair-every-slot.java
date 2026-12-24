class Solution {
    public int[] meetingScheduler(int[][] slots1, int[][] slots2, int duration) {
        int[] best = new int[0];
        for (int[] first : slots1) {
            for (int[] second : slots2) {
                int start = Math.max(first[0], second[0]); // the later start
                int end = Math.min(first[1], second[1]); // the earlier end
                int length = end - start;
                if (length >= duration && (best.length == 0 || start < best[0])) {
                    best = new int[]{start, start + duration};
                }
            }
        }
        return best;
    }
}
