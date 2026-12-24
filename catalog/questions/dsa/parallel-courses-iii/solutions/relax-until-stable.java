class Solution {
    public int minimumTime(int n, int[][] relations, int[] time) {
        int[] finish = time.clone();  // finish[i] is the earliest month course i + 1 can finish, as far as known so far
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] r : relations) {
                int before = r[0], course = r[1];
                int candidate = finish[before - 1] + time[course - 1];
                if (candidate > finish[course - 1]) {
                    finish[course - 1] = candidate;
                    changed = true;
                }
            }
        }
        int latest = 0;
        for (int f : finish) latest = Math.max(latest, f);
        return latest;
    }
}
