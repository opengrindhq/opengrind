class Solution {
    public long taskSchedulerII(int[] tasks, int space) {
        long day = 0;
        Map<Integer, Long> lastDay = new HashMap<>();
        for (int task : tasks) {
            long nextDay = day + 1;
            long ready = 1; // a new type has no rest to wait out
            if (lastDay.containsKey(task)) {
                long last = lastDay.get(task);
                ready = last + space + 1;
            }
            day = Math.max(nextDay, ready);
            lastDay.put(task, day);
        }
        return day;
    }
}
