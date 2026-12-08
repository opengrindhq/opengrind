class Solution {
    public int maxTaskAssign(int[] tasks, int[] workers, int pills, int strength) {
        Arrays.sort(tasks);
        Arrays.sort(workers);
        int lo = 0, hi = Math.min(tasks.length, workers.length);
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            if (canFinish(tasks, workers, pills, strength, mid)) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }

    // The k easiest tasks against the k strongest workers, walked from the weakest of them up.
    private boolean canFinish(int[] tasks, int[] workers, int pills, int strength, int k) {
        ArrayDeque<Integer> window = new ArrayDeque<>();  // tasks reachable with a pill, easiest first
        int nextTask = 0, left = pills;
        for (int i = workers.length - k; i < workers.length; i++) {
            long w = workers[i];
            while (nextTask < k && tasks[nextTask] <= w + strength) {
                window.addLast(tasks[nextTask++]);
            }
            if (!window.isEmpty() && window.peekFirst() <= w) {
                window.pollFirst();
            } else if (!window.isEmpty() && left > 0) {
                window.pollLast();
                left--;
            } else {
                return false;
            }
        }
        return true;
    }
}
