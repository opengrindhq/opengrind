class Solution {
    public int earliestSlot(int[][] intervals, int duration) {
        int[] candidates = new int[intervals.length + 1]; // the earliest fit starts at 0 or where a meeting ends
        for (int i = 0; i < intervals.length; i++) candidates[i + 1] = intervals[i][1];
        Arrays.sort(candidates);
        for (int candidate : candidates) {
            int finish = candidate + duration;
            if (finish > 1440) break; // later starts run past midnight too
            boolean fits = true;
            for (int[] meeting : intervals) {
                int start = meeting[0], end = meeting[1];
                if (start < finish && candidate < end) { // the two share some time
                    fits = false;
                    break;
                }
            }
            if (fits) return candidate;
        }
        return -1;
    }
}
