class Solution {
    public int[] assignTasks(int[] servers, int[] tasks) {
        long[] freeAt = new long[servers.length];  // the second each server is free again
        int[] answers = new int[tasks.length];
        for (int j = 0; j < tasks.length; j++) {
            long first = freeAt[0];
            for (long second : freeAt) first = Math.min(first, second);
            long start = Math.max(j, first);  // the arrival, or the first finish if every server is busy
            int server = -1;
            for (int i = 0; i < servers.length; i++) {
                // Free by then, and strictly lighter, so a tie keeps the lower index.
                if (freeAt[i] <= start && (server == -1 || servers[i] < servers[server])) server = i;
            }
            long finish = start + tasks[j];
            freeAt[server] = finish;
            answers[j] = server;
        }
        return answers;
    }
}
