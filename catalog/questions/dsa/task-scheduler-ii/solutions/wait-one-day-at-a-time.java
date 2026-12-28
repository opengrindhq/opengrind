class Solution {
    public long taskSchedulerII(int[] tasks, int space) {
        // Day by day: a task waits while its type is still resting.
        long day = 0;
        Map<Integer, Long> readyOn = new HashMap<>();
        for (int task : tasks) {
            long ready = readyOn.getOrDefault(task, 1L);
            long today = day + 1;
            while (today < ready) {
                today += 1;
            }
            day = today;
            readyOn.put(task, day + space + 1);
        }
        return day;
    }
}
