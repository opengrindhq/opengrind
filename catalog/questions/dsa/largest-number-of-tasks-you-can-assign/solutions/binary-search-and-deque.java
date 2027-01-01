class Solution {
    public int maxTaskAssign(int[] tasks, int[] workers, int pills, int strength) {
        Arrays.sort(tasks);
        Arrays.sort(workers);
        int lo = 0, hi = Math.min(tasks.length, workers.length);
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (canFinish(tasks, workers, pills, strength, mid)) {
                lo = mid;  // mid works, so every smaller count does too
            } else {
                hi = mid - 1;  // mid is too many, so every bigger count is too
            }
        }
        return lo;
    }

    // The k easiest tasks against the k strongest workers, walked from the weakest of them up.
    private boolean canFinish(int[] tasks, int[] workers, int pills, int strength, int k) {
        ArrayDeque<Integer> window = new ArrayDeque<>();  // positions of untaken tasks within reach of a pill, easiest first
        int m = workers.length, nextTask = 0, left = pills;
        for (int i = m - k; i < m; i++) {
            long w = workers[i];
            long reach = w + strength;
            while (nextTask < k && tasks[nextTask] <= reach) {
                window.addLast(nextTask);
                nextTask++;
            }
            boolean alone = !window.isEmpty() && tasks[window.peekFirst()] <= w;
            int task;
            if (alone) {
                task = window.pollFirst();  // the easiest task, with no pill
            } else if (!window.isEmpty() && left > 0) {
                left--;
                task = window.pollLast();  // the hardest task a pill can reach
            } else {
                task = -1;
            }
            if (task < 0) return false;  // this worker has nothing to do, so k is too many
        }
        return true;
    }
}
