class Solution {
    public int minProcessingTime(int[] processorTime, int[] tasks) {
        int[] starts = processorTime.clone();
        Arrays.sort(starts);
        // Arrays.sort puts the shortest first, so the longest-first order is this array read from its end.
        int[] shortestFirst = tasks.clone();
        Arrays.sort(shortestFirst);
        // A finish time is at most 2,000,000,000, which still fits in an int.
        int latest = 0;
        for (int i = 0; i < starts.length; i++) {
            int freeAt = starts[i];
            // Each processor's group is the next four tasks from the end, and the first of them is its longest.
            int first = 4 * i;
            int longest = shortestFirst[shortestFirst.length - 1 - first];
            int finish = freeAt + longest;
            latest = Math.max(latest, finish);
        }
        return latest;
    }
}
