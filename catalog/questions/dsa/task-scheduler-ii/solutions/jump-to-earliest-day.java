class Solution {
    public long taskSchedulerII(int[] tasks, int space) {
        long day = 0;
        Map<Integer, Long> lastDay = new HashMap<>();
        for (int task : tasks) {
            day += 1;
            if (lastDay.containsKey(task)) {
                day = Math.max(day, lastDay.get(task) + space + 1);
            }
            lastDay.put(task, day);
        }
        return day;
    }
}
