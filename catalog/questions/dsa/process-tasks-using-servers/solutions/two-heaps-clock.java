class Solution {
    public int[] assignTasks(int[] servers, int[] tasks) {
        // {weight, index} for free servers; {second free again, index} for busy ones.
        PriorityQueue<int[]> free = new PriorityQueue<>((a, b) ->
                a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        PriorityQueue<long[]> busy = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        for (int i = 0; i < servers.length; i++) free.add(new int[]{servers[i], i});
        int[] answers = new int[tasks.length];
        long now = 0;
        for (int j = 0; j < tasks.length; j++) {
            now = Math.max(now, j);  // the task arrives at second j, or later if it waited
            if (free.isEmpty()) now = Math.max(now, busy.peek()[0]);
            while (!busy.isEmpty() && busy.peek()[0] <= now) {
                int done = (int) busy.poll()[1];
                free.add(new int[]{servers[done], done});
            }
            int server = free.poll()[1];
            long finish = now + tasks[j];
            busy.add(new long[]{finish, server});
            answers[j] = server;
        }
        return answers;
    }
}
