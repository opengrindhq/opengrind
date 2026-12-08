class Solution {
    public int minProcessingTime(int[] processorTime, int[] tasks) {
        int[] starts = processorTime.clone();
        Arrays.sort(starts);
        int[] longestFirst = tasks.clone();
        Arrays.sort(longestFirst);
        long best = 0;
        for (int i = 0; i < starts.length; i++) {
            // Each processor's group is the next four tasks from the top, and its longest is the first of them.
            long finish = (long) starts[i] + longestFirst[longestFirst.length - 1 - 4 * i];
            best = Math.max(best, finish);
        }
        return (int) best;
    }
}
